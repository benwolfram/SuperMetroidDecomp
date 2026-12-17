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
        for (int update = 0; update < 30; update++)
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

    /// <summary>
    /// Watches the sight's start as she aims freely, update by update: as she aims smoothly it never jumps more than a
    /// few pixels, and when a change of her pose or side moves her arm cannon it glides there from where it was, nearer
    /// each update, and is on it within <see cref="Samus.SightGlideUpdates"/> updates. Begin it with her aim settled.
    /// </summary>
    private sealed class SightWatch(bool smooth = true)
    {
        private int _sinceChange = Samus.SightGlideUpdates;

        /// <summary>
        /// Whether she is aimed smoothly, a D-pad step an update at most, so the sight moves a few pixels at most. A flick
        /// of the stick swings her aim faster, and her arm cannon may jump so far as she faces the other way that each
        /// even step of the sight's glide to it is more than a few pixels.
        /// </summary>
        private bool Smooth { get; } = smooth;

        /// <summary>How many changes of her pose or side left the sight gliding to her arm cannon.</summary>
        public int Glides { get; private set; }

        /// <summary>How many changes of her pose or side it has seen.</summary>
        public int Changes { get; private set; }

        /// <summary>Runs <paramref name="step"/>, one update of <paramref name="play"/>, and expects the sight to have moved as above.</summary>
        public void Step(GlitchPlay play, Action step, string how)
        {
            Samus samus = play.Samus;
            Vector2 tip = samus.SightStart;
            float glide = samus.SightGlide.Length();
            (Aim, Facing) pose = (samus.Aim, samus.Facing);
            step();
            string at = $"{how}, at {samus.FreeHeading} ({pose} to {(samus.Aim, samus.Facing)})";
            bool changed = (samus.Aim, samus.Facing) != pose;
            if (Smooth)
                Expect.True(tip.DistanceTo(samus.SightStart) <= 4, $"{at}, the sight moves on and does not jump: {tip} to {samus.SightStart}");
            if (changed)
            {
                _sinceChange = 0;
                Changes++;
                if (samus.SightGlide != Vector2.Zero)
                    Glides++;
            }
            else
            {
                _sinceChange++;
                Expect.True(samus.SightGlide.Length() <= glide + 0.001f,
                    $"{at}, with her pose and side kept, the sight only nears her arm cannon: {glide} to {samus.SightGlide.Length()}");
            }

            if (_sinceChange >= Samus.SightGlideUpdates)
                Expect.Equal(Vector2.Zero, samus.SightGlide, $"{at}, {_sinceChange} updates after her pose or side last changed, the sight is on her arm cannon");
        }
    }

    [Check]
    public void TheSightLeavesHerArmCannonGlidingToItWhenHerPoseOrSideChanges()
    {
        GameAction plant = new("pad_plant");
        var reach = new Dictionary<(Aim, Facing), float>();
        int glides = 0, changes = 0, settled = 0;

        void Watch(string how, Action<GlitchPlay> setUp, Action<GlitchPlay, int> step, int updates)
        {
            using GlitchPlay play = Pad(Floor());
            setUp(play);
            var watch = new SightWatch();
            for (int update = 0; update < updates; update++)
            {
                watch.Step(play, () => step(play, update), how);
                Samus samus = play.Samus;
                if (samus.SightGlide != Vector2.Zero || samus.ArmBend is not { } bend)
                    continue;
                // Settled, the sight starts at her arm cannon's end: looking up, at its top over her helmet; otherwise
                // as far from her shoulder as her pose holds it, however her arm turns.
                settled++;
                if (bend.Leans)
                    Expect.True(Math.Abs(samus.BarrelTip.Y + 33) <= 0.01f, $"{how}, at {samus.FreeHeading} looking up, the sight starts at the top of her arm cannon: {samus.BarrelTip}");
                else if (reach.TryGetValue((samus.Aim, samus.Facing), out float far))
                    Expect.True(Math.Abs(bend.Joint.DistanceTo(samus.BarrelTip) - far) <= 0.01f,
                        $"{how}, at {samus.FreeHeading}, {samus.Aim} facing {samus.Facing}, the sight starts at her arm cannon's end, {far} from her shoulder: {bend.Joint.DistanceTo(samus.BarrelTip)}");
                else
                    reach[(samus.Aim, samus.Facing)] = bend.Joint.DistanceTo(samus.BarrelTip);
            }

            glides += watch.Glides;
            changes += watch.Changes;
        }

        // The D-pad round over the top each way, and down to straight down on either side.
        foreach ((int x, GameAction ahead, GameAction over) in new[] { (256, GameAction.Right, GameAction.Left), (-256, GameAction.Left, GameAction.Right) })
            Watch($"the D-pad from {ahead} over the top to {over} and down",
                play => Settle(play, LeftAt((x, 0)), plant, ahead),
                (play, update) => play.Step(plant, update < 40 ? GameAction.Up : update < 100 ? over : update < 160 ? GameAction.Down : GameAction.Up),
                220);

        // The stick swept slowly all the way round each way, across straight up and straight down.
        foreach (int way in new[] { 1, -1 })
            Watch($"the stick swept round {(way > 0 ? "clockwise" : "anticlockwise")}",
                play => Settle(play, LeftAt(Along(0)), plant),
                (play, update) => play.StepSticks(LeftAt(Along(way * update)), plant),
                (2 * Turns.PerTurn) + 20);

        Expect.True(changes >= 8, $"her pose and side changed as she aimed round: {changes}");
        Expect.True(glides > 0, $"a change of her pose or side left the sight gliding to her arm cannon: {glides}");
        Expect.True(reach.Count >= 3 && settled > 100, $"the sight was seen settled at her arm cannon in her poses: {reach.Count} poses, {settled} updates");
    }

    [Check]
    public void HerFreeAimReachesStraightDownAndOnRoundOnEitherSide()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((0, 256)), plant, GameAction.Down);
        Expect.Equal(Turns.PerTurn / 4, play.Samus.FreeHeading, "the stick straight down aims her straight down");
        Settle(play, LeftAt((-40, 250)), plant, GameAction.Down);
        Expect.Equal(Facing.Right, play.Samus.Facing, "just past straight down, she keeps her side");
        Settle(play, LeftAt((-100, 236)), plant, GameAction.Down);
        Expect.Equal(Facing.Left, play.Samus.Facing, "farther to the left of straight down, she faces left");
        Expect.Equal(Aim.DiagonalDown, play.Samus.Aim, "her body leaning down, the arm turned down from it");

        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        for (int update = 0; update < 30; update++)
            play.Step(plant, GameAction.Down);
        Expect.Equal(Turns.PerTurn / 4, play.Samus.FreeHeading, "the D-pad's down stops her aim straight down");
        Expect.Equal(Facing.Right, play.Samus.Facing, "facing the way she was");
        play.Step(plant, GameAction.Right);
        Expect.Equal((Turns.PerTurn / 4) - 3, play.Samus.FreeHeading, "and right from there turns it back up her right side, not on through straight down");

        Settle(play, LeftAt((-256, 0)), plant, GameAction.Left);
        for (int update = 0; update < 30; update++)
            play.Step(plant, GameAction.Down);
        Expect.Equal(Turns.PerTurn / 4, play.Samus.FreeHeading, "facing left, the D-pad's down stops her aim straight down too");
        Expect.Equal(Facing.Left, play.Samus.Facing, "facing left still");
        play.Step(plant, GameAction.Left);
        Expect.Equal((Turns.PerTurn / 4) + 3, play.Samus.FreeHeading, "and left from there turns it back up her left side");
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

    /// <summary>
    /// Her sight reaches farther the better her suit: the Power Suit's least, the Varia Suit's 112 pixels, the
    /// Gravity Suit's past the screen's farthest corner, with a tighter glow.
    /// </summary>
    [Check]
    public void HerSightReachesFartherTheBetterHerSuit()
    {
        AimSightRules.Feel power = AimSightRules.FeelOf(AimSightRules.Suit.Power), varia = AimSightRules.FeelOf(AimSightRules.Suit.Varia), gravity = AimSightRules.FeelOf(AimSightRules.Suit.Gravity);
        Expect.Equal(112, varia.Reach, "the Varia Suit's sight reaches 112 pixels");
        Expect.True(power.Reach < varia.Reach && varia.Reach < gravity.Reach, $"reach rises with the suit: {power.Reach}, {varia.Reach}, {gravity.Reach}");
        Expect.Equal(AimSightRules.Endless, gravity.Reach, "the Gravity Suit's sight has no end");
        Expect.True(AimSightRules.Endless > MathF.Sqrt((256 * 256) + (224 * 224)), "no end on the screen, wherever she stands");
        Expect.True(gravity.Glow < varia.Glow && gravity.FarStrength > varia.FarStrength, "the Gravity Suit's sight is tighter and holds its strength farther out");
    }

    /// <summary>
    /// In the Power Suit her sight wavers and now and then cuts out for a few updates; in the Varia and Gravity Suits it
    /// never does, though it still breathes; and the same update always shows the same.
    /// </summary>
    [Check]
    public void ThePowerSuitsSightWaversAndCutsOutTheOthersHoldSteady()
    {
        var cuts = new List<int>();
        int run = 0;
        float least = 1, most = 0;
        for (long update = 0; update < 6000; update++)
        {
            float strength = AimSightRules.Strength(AimSightRules.Suit.Power, update);
            Expect.Equal(strength, AimSightRules.Strength(AimSightRules.Suit.Power, update), "the same update shows the same");
            if (strength == 0)
            {
                run++;
                continue;
            }

            if (run > 0)
                cuts.Add(run);
            run = 0;
            (least, most) = (Math.Min(least, strength), Math.Max(most, strength));
        }

        Expect.True(cuts.Count is > 15 and < 40, $"the Power Suit's sight cuts out now and then: {cuts.Count} times in 6000 updates");
        Expect.True(cuts.All(length => length is >= 2 and <= 5), $"for two to five updates: {string.Join(",", cuts)}");
        Expect.True(most - least > 0.2f && least > 0.6f, $"lit, it wavers but stays strong: {least} to {most}");

        foreach (AimSightRules.Suit suit in (AimSightRules.Suit[])[AimSightRules.Suit.Varia, AimSightRules.Suit.Gravity])
        {
            float low = 1, high = 0;
            for (long update = 0; update < 6000; update++)
            {
                float strength = AimSightRules.Strength(suit, update);
                (low, high) = (Math.Min(low, strength), Math.Max(high, strength));
            }

            Expect.True(low > 0.85f && high - low is > 0.02f and < 0.16f, $"the {suit} Suit's sight never cuts out and breathes a little: {low} to {high}");
        }
    }

    /// <summary>Each suit's sight has a colour of its own.</summary>
    [Check]
    public void EachSuitsSightHasItsOwnColour()
    {
        var colours = Enum.GetValues<AimSightRules.Suit>().Select(AimSightRules.ColourOf).ToList();
        Expect.Equal(colours.Count, colours.Distinct().Count(), $"three colours: {string.Join(", ", colours)}");
        (byte red, byte green, byte blue) power = AimSightRules.ColourOf(AimSightRules.Suit.Power), varia = AimSightRules.ColourOf(AimSightRules.Suit.Varia);
        Expect.True(power.red > varia.red && power.green > varia.green && power.blue > varia.blue, $"the Power Suit's a lighter red, the Varia Suit's a darker: {power}, {varia}");
        Expect.True(AimSightRules.FeelOf(AimSightRules.Suit.Varia).Brightness > AimSightRules.FeelOf(AimSightRules.Suit.Power).Brightness, "the Varia Suit's darker red is drawn stronger, so it does not look the weaker");
    }

    /// <summary>
    /// The sight lights the room along it: lights evenly spaced along it, at most so far apart while few enough, the last
    /// at its end, and no more than a handful however long it reaches.
    /// </summary>
    [Check]
    public void HerSightLightsTheRoomAlongIt()
    {
        foreach (float length in (float[])[5, 40, 88, 112, 190, 512])
        {
            var shares = AimSightRules.LightsAlong(length).ToList();
            Expect.True(shares.Count is >= 1 and <= AimSightRules.MostLights, $"{length} px: {shares.Count} lights");
            Expect.Equal(1f, shares[^1], $"{length} px: the last at its end");
            float gap = length / shares.Count;
            Expect.True(shares.Count == AimSightRules.MostLights || gap <= AimSightRules.LightEvery, $"{length} px: {gap} px apart");
            Expect.True(shares.Zip(shares.Skip(1)).All(pair => MathF.Abs(pair.Second - pair.First - (1f / shares.Count)) < 0.001f), $"{length} px: evenly spaced");
        }

        Expect.Equal(4, AimSightRules.LightsAlong(112).Count(), "the Varia Suit's whole reach holds four");
    }

    /// <summary>
    /// Where the sight lands on something it throws sparks back the way it came, which fly out, fall and fade, a few
    /// at a time, and the same on the same update.
    /// </summary>
    [Check]
    public void WhereHerSightLandsItThrowsSparksBack()
    {
        var back = new Godot.Vector2(-1, 0);
        for (long update = 100; update < 400; update++)
        {
            var sparks = AimSightRules.Sparks(back, update).ToList();
            Expect.Equal(AimSightRules.SparkLife / AimSightRules.SparkEvery, sparks.Count, $"update {update}: a spark each update, each living its life");
            Expect.True(sparks.All(spark => spark.Strength is > 0 and <= 1), $"update {update}: each fading");
            Expect.True(sparks.Any(spark => spark.At.Length() > 4), $"update {update}: they fly out");
            Expect.True(sparks.All(spark => spark.At.X <= 0.01f), $"update {update}: back the way the line came");
            Expect.Equal(sparks.Count, AimSightRules.Sparks(back, update).Zip(sparks).Count(pair => pair.First == pair.Second), "the same update shows the same");
        }

        // Thrown level, as many rise as dip, so they sag on the whole as they fall.
        float sag = Enumerable.Range(0, 600).SelectMany(update => AimSightRules.Sparks(back, update)).Average(spark => spark.At.Y);
        Expect.True(sag > 0.3f, $"they fall as they fly: {sag} px down on the whole");
    }

    /// <summary>
    /// Light moves along every suit's sight, faintly: a grain that differs pixel to pixel and update to update in the
    /// Power Suit, ripples running out from the barrel in the Varia and Gravity Suits.
    /// </summary>
    [Check]
    public void LightMovesAlongEverySuitsSight()
    {
        foreach (AimSightRules.Suit suit in Enum.GetValues<AimSightRules.Suit>())
        {
            float most = Enumerable.Range(0, 400).SelectMany(update => Enumerable.Range(0, 112).Select(gone => MathF.Abs(AimSightRules.Shimmer(suit, update, gone)))).Max();
            Expect.True(most is > 0.03f and < 0.2f, $"the {suit} Suit's moves, faintly: at most {most}");
        }

        float Grain(long update, int gone) => AimSightRules.Shimmer(AimSightRules.Suit.Power, update, gone);
        Expect.True(Enumerable.Range(0, 40).Select(gone => Grain(10, gone)).Distinct().Count() > 30, "the Power Suit's grain differs pixel to pixel");
        Expect.True(Enumerable.Range(0, 40).Count(gone => Grain(10, gone) != Grain(12, gone)) > 30, "and changes as the updates go");
        Expect.Equal(Grain(10, 5), Grain(11, 5), "every other update");

        foreach (AimSightRules.Suit suit in (AimSightRules.Suit[])[AimSightRules.Suit.Varia, AimSightRules.Suit.Gravity])
        {
            // Running outward, light falls where it rises farther out: as time goes the slope along it comes in.
            float S(long update, int gone) => AimSightRules.Shimmer(suit, update, gone);
            float drift = Enumerable.Range(0, 112).Sum(gone => (S(31, gone) - S(30, gone)) * (S(30, gone + 1) - S(30, gone)));
            Expect.True(drift < 0, $"the {suit} Suit's ripples run outward: {drift}");
        }
    }

    /// <summary>In the Varia Suit a faint pulse runs out along her sight from the barrel; in the others, none.</summary>
    [Check]
    public void TheVariaSuitsSightHasAPulseRunningOutAlongIt()
    {
        float Peak(long update) => Enumerable.Range(0, 112).MaxBy(gone => AimSightRules.Pulse(AimSightRules.Suit.Varia, update, gone));
        Expect.True(Peak(5) < Peak(10) && Peak(10) < Peak(20), $"it runs outward: {Peak(5)}, {Peak(10)}, {Peak(20)}");
        Expect.True(AimSightRules.Pulse(AimSightRules.Suit.Varia, 10, Peak(10)) is > 0.1f and < 0.3f, "faintly");
        foreach (AimSightRules.Suit suit in (AimSightRules.Suit[])[AimSightRules.Suit.Power, AimSightRules.Suit.Gravity])
            Expect.True(Enumerable.Range(0, 200).All(update => AimSightRules.Pulse(suit, update, 20) == 0), $"the {suit} Suit's sight has none");
    }

    /// <summary>
    /// Her sight flares as her beam charges, stronger the fuller the charge, and once full it throbs; its glow widens
    /// with it. With no charge it is as it was.
    /// </summary>
    [Check]
    public void HerSightFlaresAsHerBeamChargesAndThrobsWhenFull()
    {
        Expect.Equal(0.8f, AimSightRules.Charged(0.8f, 0, false, 10), "no charge, no change");
        float half = AimSightRules.Charged(0.8f, 0.5f, false, 10), most = AimSightRules.Charged(0.8f, 1, false, 10);
        Expect.True(0.8f < half && half < most, $"fuller, stronger: {half}, {most}");
        Expect.True(AimSightRules.Charged(0, 0.5f, false, 10) > 0.5f, "a Power Suit line cut out shows while she charges");
        var full = Enumerable.Range(0, 16).Select(update => AimSightRules.Charged(0.8f, 1, true, update)).ToList();
        Expect.True(full.Max() - full.Min() > 0.15f, $"full, it throbs: {full.Min()} to {full.Max()}");
        Expect.True(AimSightRules.ChargeWidens(1, far: false) > AimSightRules.ChargeWidens(0.5f, far: false) && AimSightRules.ChargeWidens(0, far: true) == 1, "its glow widens with the charge");
    }

    /// <summary>
    /// At the water's surface her sight bends as light does: going in, toward the straight down; coming out, away from
    /// it; too slant to come out, back under. Straight down it goes on straight. Under water it reaches less far, short
    /// of the Gravity Suit, and its glow scatters wider.
    /// </summary>
    [Check]
    public void HerSightBendsAtTheWatersSurface()
    {
        Godot.Vector2 Way(float degrees) => Godot.Vector2.Right.Rotated(Godot.Mathf.DegToRad(degrees));
        (Godot.Vector2 into, bool under) = AimSightRules.Bend(Way(45), fromUnder: false);
        Expect.True(under && MathF.Abs(into.X) < Way(45).X && into.Y > 0, $"into the water, steeper: {into}");
        Expect.True(MathF.Abs(into.Length() - 1) < 0.001f, "still a pixel long");
        (Godot.Vector2 straight, _) = AimSightRules.Bend(Way(90), fromUnder: false);
        Expect.True(MathF.Abs(straight.X) < 0.001f && straight.Y > 0.999f, "straight down, straight on");
        (Godot.Vector2 outOf, bool stillUnder) = AimSightRules.Bend(Way(-60), fromUnder: true);
        Expect.True(!stillUnder && MathF.Abs(outOf.X) > Way(-60).X && outOf.Y < 0, $"out of it, flatter: {outOf}");
        (Godot.Vector2 back, bool backUnder) = AimSightRules.Bend(Way(-20), fromUnder: true);
        Expect.True(backUnder && back.Y > 0 && back.X > 0, $"too slant to leave, back under: {back}");
        Expect.Equal(1f, AimSightRules.UnderwaterCost(AimSightRules.Suit.Gravity), "the Gravity Suit sees as far under water");
        Expect.True(AimSightRules.UnderwaterCost(AimSightRules.Suit.Power) > 1 && AimSightRules.UnderwaterCost(AimSightRules.Suit.Varia) > 1, "the others less far");
        Expect.True(AimSightRules.UnderwaterScatter > 1, "under water its glow is wider");
    }

    /// <summary>
    /// The water's surface throws a little of her sight back where it goes through: hardly any head on, more and more
    /// the slanter it meets it, all of it where it is too slant to leave. The line thrown back leaves as it came, mirrored.
    /// </summary>
    [Check]
    public void HerSightGlancesOffTheWaterMoreTheSlanterItMeetsIt()
    {
        Godot.Vector2 Way(float degrees) => Godot.Vector2.Right.Rotated(Godot.Mathf.DegToRad(degrees));
        float headOn = AimSightRules.Reflects(Way(90), fromUnder: false);
        Expect.True(headOn is > 0.01f and < 0.03f, $"head on, hardly any: {headOn}");
        float[] slanter = [.. new[] { 60f, 40f, 20f, 5f }.Select(degrees => AimSightRules.Reflects(Way(degrees), fromUnder: false))];
        Expect.True(slanter.Zip(slanter.Skip(1)).All(pair => pair.Second > pair.First), $"more the slanter: {string.Join(", ", slanter)}");
        Expect.True(AimSightRules.Reflects(Way(40), fromUnder: false) < 0.05f, "barely any at a middling slant");
        Expect.True(AimSightRules.Reflects(Way(5), fromUnder: false) > 0.5f, "most of it, grazing");
        Expect.Equal(1f, AimSightRules.Reflects(Way(-20), fromUnder: true), "all of it, too slant to leave the water");
        Expect.True(AimSightRules.Reflects(Way(-90), fromUnder: true) < 0.03f, "hardly any, straight up out of it");
        Godot.Vector2 back = AimSightRules.Mirrored(Way(30));
        Expect.True(MathF.Abs(back.X - Way(30).X) < 0.001f && MathF.Abs(back.Y + Way(30).Y) < 0.001f, $"mirrored: {back}");
    }

    /// <summary>
    /// Under water her sight fades with depth as red light does, the Gravity Suit's green hardly at all; the surface it
    /// meets swells in the real water look's waves and tilts the way it bends.
    /// </summary>
    [Check]
    public void HerSightFadesWithDepthAndBendsWithTheWaves()
    {
        Expect.Equal(1f, AimSightRules.UnderwaterFade(AimSightRules.Suit.Power, 0), "none faded at the surface");
        float red = AimSightRules.UnderwaterFade(AimSightRules.Suit.Power, 60), green = AimSightRules.UnderwaterFade(AimSightRules.Suit.Gravity, 60);
        Expect.True(red is > 0.3f and < 0.6f, $"red half gone 60 pixels down: {red}");
        Expect.True(green > 0.85f, $"green barely faded: {green}");
        Expect.Equal(red, AimSightRules.UnderwaterFade(AimSightRules.Suit.Varia, 60), "the Varia's red fades as the Power Suit's");
        Expect.True(AimSightRules.UnderwaterFade(AimSightRules.Suit.Power, 120) < red, "less left deeper");

        float[] heights = [.. Enumerable.Range(0, 600).Select(update => AimSightRules.SurfaceWave(40, update))];
        Expect.True(heights.Max() > 0.8f && heights.Min() < -0.8f, $"swells about a pixel each way: {heights.Min()}..{heights.Max()}");
        Expect.True(heights.All(height => MathF.Abs(height) <= 1.3f), "never more than its waves");
        Expect.True(heights.Zip(heights.Skip(1)).All(pair => MathF.Abs(pair.Second - pair.First) < 0.1f), "swells slowly");
        const float x = 70, step = 0.01f;
        float measured = (AimSightRules.SurfaceWave(x + step, 33) - AimSightRules.SurfaceWave(x - step, 33)) / (2 * step);
        Expect.True(MathF.Abs(measured - AimSightRules.SurfaceSlope(x, 33)) < 0.001f, $"its slope is its waves': {measured}");

        Godot.Vector2 down = Godot.Vector2.Down;
        (Godot.Vector2 flat, _) = AimSightRules.Bend(down, fromUnder: false);
        (Godot.Vector2 tilted, bool under) = AimSightRules.Bend(down, fromUnder: false, slope: 0.08f);
        Expect.True(under && MathF.Abs(flat.X) < 0.001f && tilted.X < -0.005f, $"a tilted surface bends even the straight down: {tilted}");
        float surfaceDown = -MathF.Sin(MathF.Atan(0.08f));
        Expect.True(tilted.X > surfaceDown + 0.01f, $"but only part way to the tilted surface's straight down: {tilted}");
        Expect.True(MathF.Abs(tilted.Length() - 1) < 0.001f, "still a pixel long");
        Godot.Vector2 back = AimSightRules.Mirrored(down, 0.08f);
        Expect.True(back.Y < 0 && back.X > 0.1f, $"thrown back off a tilted surface, aslant: {back}");
    }

    /// <summary>
    /// Her sight does not pop on and off: it shoots out from the barrel over a few updates when she plants, and runs out
    /// over as many when she lets go.
    /// </summary>
    [Check]
    public void HerSightShootsOutAndRunsOut()
    {
        var growing = Enumerable.Range(0, AimSightRules.SnapUpdates).Select(update => AimSightRules.Grown(update)).ToList();
        Expect.True(growing[0] > 0 && growing[0] < 1, $"on the first update, part of it: {growing[0]}");
        Expect.True(growing.Zip(growing.Skip(1)).All(pair => pair.First < pair.Second), "growing");
        Expect.Equal(1f, growing[^1], $"whole after {AimSightRules.SnapUpdates} updates");
        Expect.True(AimSightRules.SnapUpdates <= 4, "quickly: it is still a sight");
        var leaving = Enumerable.Range(0, AimSightRules.SnapUpdates).Select(update => AimSightRules.Left(update)).ToList();
        Expect.True(leaving[0] > 0 && leaving[0] < 1, $"on letting go, part of it left: {leaving[0]}");
        Expect.True(leaving.Zip(leaving.Skip(1)).All(pair => pair.First > pair.Second), "running out");
        Expect.Equal(0f, leaving[^1], "gone after as many");
    }

    /// <summary>
    /// Her sight shows what her weapon would do there: a diamond where a missile would land, the grapple's flashing
    /// blue on what it would latch to, and sparks bright off an enemy her shots hurt, dull off what they cannot.
    /// </summary>
    [Check]
    public void HerSightShowsWhatHerWeaponWouldDoWhereItLands()
    {
        Expect.Equal(12, AimSightRules.MissileMark.Distinct().Count(), "a diamond of twelve pixels");
        Expect.True(AimSightRules.MissileMark.All(pixel => MathF.Abs(pixel.X) + MathF.Abs(pixel.Y) == 3), "its edge, three out, the middle clear");
        var flashes = Enumerable.Range(0, 32).Select(update => AimSightRules.GrappleFlash(update)).Distinct().ToList();
        Expect.True(flashes.Count == 2 && flashes.Min() < 0.8f, "the grapple's blue flashes");
        (float hurtWhite, float hurt) = AimSightRules.SparkLook(true);
        (float dullWhite, float dull) = AimSightRules.SparkLook(false);
        Expect.True(hurt > dull && hurtWhite > dullWhite, "bright off what her shots hurt, dull off what they cannot");
    }

    /// <summary>The light her sight adds keeps to the SNES's colours: each part one of 32 steps.</summary>
    [Check]
    public void HerSightKeepsToTheSnessColours()
    {
        for (int n = 0; n <= 1000; n++)
        {
            float value = n / 1000f, step = AimSightRules.FiveBit(value) * 31;
            Expect.True(MathF.Abs(step - MathF.Round(step)) < 0.001f, $"{value}: one of 32 steps");
            Expect.True(MathF.Abs(AimSightRules.FiveBit(value) - value) <= 0.5f / 31 + 0.0001f, $"{value}: the nearest");
        }

        Expect.Equal(1f, AimSightRules.FiveBit(1.4f), "more light than full is full");
    }

    /// <summary>
    /// Her body follows her aim: looking up, her arm cannon over her helmet, near straight up; leaning down past a
    /// little under level; diagonally up between. She holds each pose a little past where she takes it, and her light
    /// is thrown along her aim.
    /// </summary>
    [Check]
    public void HerBodyFollowsHerAimLookingUpAndLeaningDownAndHerSideHoldsNearStraightUp()
    {
        int up = -Turns.PerTurn / 4;
        foreach ((int fromAhead, Aim held, Aim pose) in new[]
        {
            (up, Aim.DiagonalUp, Aim.Up), (up + 8, Aim.DiagonalUp, Aim.Up), (up + 9, Aim.DiagonalUp, Aim.DiagonalUp),
            (up - 8, Aim.DiagonalUp, Aim.Up), (up + 10, Aim.Up, Aim.Up), (up + 11, Aim.Up, Aim.DiagonalUp),
            (0, Aim.DiagonalUp, Aim.DiagonalUp), (16, Aim.DiagonalUp, Aim.DiagonalUp), (17, Aim.DiagonalUp, Aim.DiagonalDown),
            (12, Aim.DiagonalDown, Aim.DiagonalDown), (11, Aim.DiagonalDown, Aim.DiagonalUp), (48, Aim.Up, Aim.DiagonalDown),
        })
            Expect.Equal(pose, Samus.FreeAimPose(fromAhead, held), $"aimed {fromAhead} from ahead, having held {held}");

        Expect.True(Near(VisorLight.Looking(Aim.DiagonalDown, 1, 200), 200 * Math.Tau / Turns.PerTurn, 0.0001), "aiming freely her light is thrown along her aim");
        Expect.True(Near(VisorLight.Looking(Aim.DiagonalDown, -1, null), 3 * Math.Tau / 8, 0.0001), "and out of it the way her pose aims");

        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        var poses = new List<Aim>();
        for (int update = 0; update < 120; update++)
        {
            play.Step(plant, update < 60 ? GameAction.Up : GameAction.Down);
            if (poses.Count == 0 || poses[^1] != play.Samus.Aim)
                poses.Add(play.Samus.Aim);
            if (play.Samus.FreeHeading == 3 * Turns.PerTurn / 4)
                Expect.Equal(0, play.Samus.ArmTurn, $"straight up, her picture's own arm cannon points along her aim, unturned: {play.Samus.ArmBend}");
        }

        Expect.Equal("DiagonalUp Up DiagonalUp DiagonalDown", string.Join(" ", poses), "from level up, and down to her lowest, her body follows");

        // As her body takes another pose her arm is drawn by another picture, at her shoulder, and the sight glides to
        // its end: as far from her shoulder as the pose holds it, and, looking up, at the top of her arm cannon over her
        // helmet.
        var reach = new Dictionary<Aim, float>();
        foreach ((int x, int y) in new[] { (256, 0), (256, 160) })
        {
            Settle(play, LeftAt((x, y)), plant);
            reach[play.Samus.Aim] = play.Samus.ArmBend!.Value.Joint.DistanceTo(play.Samus.BarrelTip);
        }

        Expect.Equal(2, reach.Count, "level she aims diagonally up, and further down she leans down");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        foreach (GameAction way in new[] { GameAction.Down, GameAction.Up })
        {
            var watch = new SightWatch();
            for (int update = 0; update < 70; update++)
            {
                watch.Step(play, () => play.Step(plant, way), $"the D-pad held {way}");
                Samus samus = play.Samus;
                // Where her arm cannon's end is drawn: the sight's start less how far it has still to glide.
                Vector2 tip = samus.BarrelTip;
                if (samus.Aim == Aim.Up)
                    Expect.True(Math.Abs(tip.Y + 33f) <= 0.01f, $"at {samus.FreeHeading} her arm cannon ends at its top over her helmet: {tip}");
                else if (samus.ArmBend is { } bend)
                    Expect.True(Math.Abs(bend.Joint.DistanceTo(tip) - reach[samus.Aim]) <= 0.01f, $"at {samus.FreeHeading} her arm cannon ends as far from her shoulder as her pose holds it: {tip}");
            }

            Expect.True(watch.Glides > 0, $"the sight glides to her arm cannon as her pose changes: {watch.Glides}");

            Expect.Equal(way == GameAction.Down ? Aim.DiagonalDown : Aim.Up, play.Samus.Aim, "having taken each pose on the way");
        }

        Settle(play, LeftAt((10, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Right, play.Samus.Facing, "just right of straight up, she faces right");
        Settle(play, LeftAt((-30, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Right, play.Samus.Facing, "just left of it, she still does");
        Settle(play, LeftAt((-120, -256)), plant, GameAction.Up, GameAction.Left);
        Expect.Equal(Facing.Left, play.Samus.Facing, "further left, she turns");
    }

    /// <summary>
    /// Steps <paramref name="play"/> once with <paramref name="sticks"/> and <paramref name="held"/>, and expects her aim
    /// to have moved on smoothly from <paramref name="was"/>, a D-pad step at most, and the sight to move on a few pixels
    /// at most, gliding to her arm cannon as <paramref name="watch"/> expects.
    /// </summary>
    private static int StepSmoothly(GlitchPlay play, SightWatch watch, int was, Sticks sticks, string how, params GameAction[] held)
    {
        watch.Step(play, () => play.StepSticks(sticks, held), how);
        int heading = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
        int turned = Math.Abs(Turns.Wrap(heading - was + (Turns.PerTurn / 2)) - (Turns.PerTurn / 2));
        Expect.True(turned <= 3, $"{how}, her aim steps on by a D-pad step at most: {was} to {heading}");
        return heading;
    }

    [Check]
    public void CrossingStraightUpHerAimMovesOnSmoothlyAndSheFacesTheOtherWayAtOnceTheSightGlidingOntoHerArmCannon()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        foreach ((int from, int to, GameAction way) in new[] { (60, -60, GameAction.Left), (-60, 60, GameAction.Right) })
        {
            Settle(play, LeftAt((from, -256)), plant, GameAction.Up);
            int was = play.Samus.FreeHeading ?? 0;
            Facing facing = play.Samus.Facing;
            var watch = new SightWatch();
            // The stick swept slowly over the top.
            for (int x = from; x != to; x += Math.Sign(to - from))
                was = StepSmoothly(play, watch, was, LeftAt((x, -256)), $"the stick swept to {x}", plant, GameAction.Up);
            for (int update = 0; update < 12; update++)
                was = StepSmoothly(play, watch, was, LeftAt((to, -256)), "the stick held over the top", plant, GameAction.Up);
            Expect.False(facing == play.Samus.Facing, "swept over the top, she faces the other way");
            Expect.Equal(Vector2.Zero, play.Samus.SightGlide, "the stick held, the sight is on her arm cannon");

            // The D-pad back over the top, and then round again.
            GameAction back = way == GameAction.Left ? GameAction.Right : GameAction.Left;
            foreach (GameAction held in new[] { back, way })
            {
                Facing before = play.Samus.Facing;
                int flips = 0;
                for (int update = 0; update < 40; update++)
                {
                    Facing faced = play.Samus.Facing;
                    was = StepSmoothly(play, watch, was, Sticks.None, $"the D-pad held {held} over the top", plant, held);
                    if (play.Samus.Facing != faced)
                        flips++;
                }

                Expect.Equal(1, flips, $"the D-pad held {held} over the top, she faces the other way once");
                Expect.False(before == play.Samus.Facing, "and stays facing it");
            }

            Expect.True(watch.Glides > 0, "facing the other way over the top left the sight gliding to her arm cannon");
        }
    }

    /// <summary>
    /// As she faces the other way about straight up or straight down her arm cannon jumps across with her, and the sight
    /// glides from where it was onto it within a few updates, never jumping. Past the side she holds about straight up or
    /// down, she faces the angle's side at once, with no turn over several updates.
    /// </summary>
    [Check]
    public void AsSheFacesTheOtherWaySheFlipsAtOnceAndTheSightGlidesOntoHerArmCannon()
    {
        GameAction plant = new("pad_plant");
        int held = Turns.PerTurn / 32;

        void Watch(string how, Action<GlitchPlay> setUp, Action<GlitchPlay, int> step, int updates, bool smooth = true)
        {
            using GlitchPlay play = Pad(Floor());
            setUp(play);
            var watch = new SightWatch(smooth);
            int flips = 0;
            for (int update = 0; update < updates; update++)
            {
                Samus samus = play.Samus;
                Facing faced = samus.Facing;
                watch.Step(play, () => step(play, update), how);
                int heading = samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
                int upright = Math.Abs((heading % (Turns.PerTurn / 2)) - (Turns.PerTurn / 4));
                (int across, _) = FreeAim.Along(heading);
                if (upright <= held)
                    Expect.Equal(faced, samus.Facing, $"{how}, at {heading}, within the side she holds about straight up or down, she does not turn");
                else if (across != 0)
                    Expect.Equal(across > 0 ? Facing.Right : Facing.Left, samus.Facing, $"{how}, at {heading}, past the side she holds, she faces the angle's side in the update it gets there");
                if (samus.Facing != faced)
                    flips++;
            }

            Expect.True(flips > 0, $"{how}, she faces the other way: {flips}");
            Expect.True(watch.Glides > 0, $"{how}, the sight glides to her arm cannon at some change: {watch.Glides}");
        }

        foreach ((GameAction across, int x) in new[] { (GameAction.Left, 120), (GameAction.Right, -120) })
            Watch($"the D-pad held {across} over the top",
                play => Settle(play, LeftAt((x, -256)), plant, GameAction.Up),
                (play, _) => play.Step(plant, across),
                40);
        foreach ((int from, int to) in new[] { (210, 170), (170, 210), (40, 90), (90, 40) })
        {
            Watch($"the stick swept from {from} to {to}",
                play => Settle(play, LeftAt(Along(from)), plant),
                (play, update) => play.StepSticks(LeftAt(Along(from + (Math.Sign(to - from) * Math.Min(update, Math.Abs(to - from))))), plant),
                Math.Abs(to - from) + 10);
            Watch($"the stick flicked from {from} to {to}",
                play => Settle(play, LeftAt(Along(from)), plant),
                (play, _) => play.StepSticks(LeftAt(Along(to)), plant),
                20,
                smooth: false);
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
        }

        // Just turned to face the other way over the top, the X-ray scope.
        Settle(play, LeftAt((60, -256)), plant, GameAction.Up);
        for (int update = 0; update < 12 && play.Samus.Facing == Facing.Right; update++)
            play.StepSticks(LeftAt((-120, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Left, play.Samus.Facing, "swept over the top, she faces left");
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

    /// <summary>
    /// The stick rolled round underneath takes her aim the shorter way, through straight down: her arm reaches on past
    /// it to the side she faces away from, and a little further she faces the other way.
    /// </summary>
    [Check]
    public void TheStickRolledUnderneathTakesHerAimThroughStraightDown()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        int down = Turns.PerTurn / 4;
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        var seen = new List<int>();
        for (int update = 0; update < 20; update++)
        {
            play.StepSticks(LeftAt((-181, 181)), plant, GameAction.Down);
            seen.Add(play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely."));
        }

        Expect.Equal(3 * Turns.PerTurn / 8, seen[^1], "the stick pushed diagonally down to the left of her settles her aim there");
        Expect.True(seen.All(angle => angle <= 3 * Turns.PerTurn / 8), $"her aim goes round underneath, never over the top: {string.Join(" ", seen)}");
        Expect.True(seen.Contains(down) || seen.Any(angle => angle < down) && seen.Any(angle => angle > down), "through straight down");
        Expect.Equal(Facing.Left, play.Samus.Facing, "and she faces left");

        Settle(play, LeftAt((181, 181)), plant, GameAction.Down);
        Expect.Equal(Turns.PerTurn / 8, play.Samus.FreeHeading, "and back the same way to the right");
        Expect.Equal(Facing.Right, play.Samus.Facing, "facing right again");
    }

    /// <summary>
    /// Every one of the 256 ways round her is hers to aim along, the stick pushed there from either side of her: no
    /// way is lost to her poses, her turns or her reach.
    /// </summary>
    [Check]
    public void TheStickAimsHerAlongEveryWayRoundFromEitherSide()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        var missed = new List<string>();
        foreach (int start in new[] { 0, Turns.PerTurn / 2 })
        {
            for (int target = 0; target < Turns.PerTurn; target++)
            {
                Settle(play, LeftAt(Along(start)), plant);
                Settle(play, LeftAt(Along(target)), plant);
                if (play.Samus.FreeHeading != target)
                    missed.Add($"{target} from {start}: {play.Samus.FreeHeading}");
            }
        }

        Expect.Equal(0, missed.Count, $"every way round: {string.Join(", ", missed)}");
    }

    /// <summary>
    /// A shot leaves along the aim of its own update, the stick swinging or not, as she faces the other way over the top
    /// and round underneath too: never along a way her aim has left.
    /// </summary>
    [Check]
    public void AShotLeavesAlongTheAimOfItsOwnUpdateEvenAsSheTurns()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant"), shot = new("pad_shot");
        int shots = 0, flipShots = 0;
        foreach ((int from, int to) in new[] { (210, 170), (40, 90), (0, 128) })
        {
            for (int pressAt = 0; pressAt < 10; pressAt++)
            {
                Settle(play, LeftAt(Along(from)), plant);
                for (int update = 0; update < 30; update++)
                    play.StepSticks(LeftAt(Along(from)), plant);
                for (int update = 0; update <= pressAt; update++)
                {
                    var before = play.Room.Projectiles.ToHashSet();
                    Facing faced = play.Samus.Facing;
                    play.StepSticks(LeftAt(Along(to)), update == pressAt ? [plant, shot] : [plant]);
                    if (update < pressAt)
                        continue;
                    Projectile fired = play.Room.Projectiles.FirstOrDefault(projectile => projectile.Launcher == play.Samus && !before.Contains(projectile))
                        ?? throw new CheckFailedException($"a shot is fired {pressAt} updates into the swing from {from} to {to}");
                    int heading = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
                    PixelOffset way = fired.Velocity.OverOneUpdate;
                    static double Of(Pixels pixels) => pixels.Whole + (pixels.Fraction / (double)Pixels.FractionsPerPixel);
                    double leaves = Math.Atan2(Of(way.Y), Of(way.X));
                    Expect.True(Near(leaves, heading * Math.Tau / Turns.PerTurn, Math.Tau / Turns.PerTurn),
                        $"{pressAt} updates into the swing from {from} to {to}, the shot leaves along her aim {heading}: {way}");
                    shots++;
                    if (play.Samus.Facing != faced)
                        flipShots++;
                }
            }
        }

        Expect.True(shots == 30 && flipShots > 0, $"shots fired, some in the update she faces the other way: {shots}, {flipShots}");
    }

    /// <summary>
    /// As she faces the other way the sight's start glides to her arm cannon, but a shot fired as it glides leaves from
    /// her arm cannon's end as her picture draws it, not from where the sight starts.
    /// </summary>
    [Check]
    public void AShotFiredAsTheSightGlidesLeavesFromHerArmCannonNotFromTheSightsStart()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant"), shot = new("pad_shot");
        Settle(play, LeftAt(Along(40)), plant);
        Facing faced = play.Samus.Facing;
        for (int update = 0; update < 10 && play.Samus.Facing == faced; update++)
            play.StepSticks(LeftAt(Along(90)), plant);
        Expect.True(play.Samus.Facing != faced, "the stick pushed down past her other side, she faces the other way");

        var before = play.Room.Projectiles.ToHashSet();
        play.StepSticks(LeftAt(Along(90)), plant, shot);
        Samus samus = play.Samus;
        Expect.True(samus.SightGlide.Length() > 8, $"the sight's start is still gliding to her arm cannon: {samus.SightGlide}");
        Projectile fired = play.Room.Projectiles.FirstOrDefault(projectile => projectile.Launcher == samus && !before.Contains(projectile))
            ?? throw new CheckFailedException("a shot is fired as the sight glides");
        var at = new Vector2(fired.Position.X.Whole - samus.Position.X.Whole, fired.Position.Y.Whole - samus.Position.Y.Whole);
        Expect.True(at.DistanceTo(samus.BarrelTip) < at.DistanceTo(samus.SightStart),
            $"the shot, at {at}, is nearer her arm cannon's end, {samus.BarrelTip}, than the sight's start, {samus.SightStart}");
    }

    /// <summary>
    /// On the update her landing ends, what she asks takes effect on the update after: PLANT pressed then turns her free
    /// aim's angle, so a shot would leave along it, but her pose waits for the next update.
    /// </summary>
    [Check]
    public void PlantedOnTheUpdateHerLandingEndsHerPoseWaitsForTheUpdateAfter()
    {
        using GlitchPlay play = Standing(Floor(), "PAD", new ProjectMod("pad_controls"));
        GameAction plant = new("pad_plant");
        for (int update = 0; update < 120 && play.Samus.State is not StandingState { LandingEndsNow: true }; update++)
            play.Step();
        Expect.True(play.Samus.State is StandingState { LandingEndsNow: true }, "she lands, and her landing's end comes");
        (Aim aim, Facing facing) = (play.Samus.Aim, play.Samus.Facing);
        Expect.Equal(Aim.Forward, aim, "she lands aiming ahead");

        play.Step(plant);
        Expect.True(play.Samus.FreeHeading is not null, "PLANT held, her free aim's angle is taken");
        Expect.Equal((aim, facing), (play.Samus.Aim, play.Samus.Facing), "on the update her landing ends, her pose and side stay as she landed");
        play.Step(plant);
        Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "on the update after, her body follows her free aim");
    }

    /// <summary>
    /// From straight down the D-pad turns her aim up the side held, the short way, whichever side she faces; down held,
    /// she stays there. From straight up it turns down the side held, or with down alone down the side she faces.
    /// </summary>
    [Check]
    public void FromStraightDownTheDPadTurnsHerAimUpTheSideHeldTheShortWay()
    {
        var free = new FreeAim([new GameAction("plant")], GameAction.Up, GameAction.Down, GameAction.Left, GameAction.Right, 3, Sight: false);
        int down = Turns.PerTurn / 4, up = 3 * Turns.PerTurn / 4;
        foreach (bool facesRight in new[] { true, false })
        {
            int Turned(int angle, params GameAction[] held) => free.Turned(angle, new GameInput(held, []), facesRight);
            string facing = facesRight ? "facing right" : "facing left";
            Expect.Equal(down + 3, Turned(down, GameAction.Down, GameAction.Left), $"{facing}, from straight down, down and left turn her toward down and left");
            Expect.Equal(down - 3, Turned(down, GameAction.Down, GameAction.Right), $"{facing}, from straight down, down and right turn her toward down and right");
            Expect.Equal(down + 3, Turned(down, GameAction.Left), $"{facing}, from straight down, left turns her up the left");
            Expect.Equal(down - 3, Turned(down, GameAction.Right), $"{facing}, from straight down, right turns her up the right");
            Expect.Equal(down, Turned(down, GameAction.Down), $"{facing}, down held, she stays at straight down");
            Expect.Equal(up - 3, Turned(up, GameAction.Up, GameAction.Left), $"{facing}, from straight up, up and left turn her toward up and left");
            Expect.Equal(up + 3, Turned(up, GameAction.Up, GameAction.Right), $"{facing}, from straight up, up and right turn her toward up and right");
            Expect.Equal(facesRight ? up + 3 : up - 3, Turned(up, GameAction.Down), $"{facing}, down from straight up turns her down the side she faces");
        }
    }

    /// <summary>The stick pushed along <paramref name="angle"/>, in 256ths of a turn, as far as it goes.</summary>
    private static (int X, int Y) Along(int angle) =>
        ((int)Math.Round(256 * Math.Cos(angle * Math.Tau / Turns.PerTurn)), (int)Math.Round(256 * Math.Sin(angle * Math.Tau / Turns.PerTurn)));

    /// <summary>
    /// Facing left her arm cannon is on her far side: what her picture shows of it is taken out and her whole arm, her
    /// right-facing picture's mirrored, is drawn behind her. Facing right her picture's own arm turns in front.
    /// </summary>
    [Check]
    public void FacingLeftHerWholeArmIsDrawnBehindHerFromHerOtherSidesPicture()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        Expect.True(play.Samus.ArmBend is { From: null, Behind: false }, "facing right her picture's own arm turns, in front of her");
        foreach ((int x, int y, string pose) in new[] { (-256, 0, "standing_right_diagonal_up"), (-181, -181, "standing_right_diagonal_up"), (-181, 181, "standing_right_diagonal_down") })
        {
            Settle(play, LeftAt((x, y)), plant, GameAction.Left);
            Expect.True(play.Samus.ArmBend is { Behind: true, From: { Mirrored: true } from }
                && from.Picture == play.Samus.Timelines.Get(pose).Steps[0].Picture,
                $"facing left at ({x}, {y}) the arm of {pose}, mirrored, is drawn behind her");
        }

        Settle(play, LeftAt((-40, -250)), plant, GameAction.Up);
        Expect.True(play.Samus.ArmBend is { Behind: true, From: null, Leans: true }, "looking up, her picture's own arm cannon leans behind her helmet");
        Expect.True(play.Samus.BarrelTip is { } tip && Math.Abs(tip.Y + 33) <= 0.01f && tip.X < -1.5f,
            $"its end, at the top of her arm cannon, leans across behind her helmet, no lower: {play.Samus.BarrelTip}");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        Settle(play, LeftAt((40, -250)), plant, GameAction.Up);
        Expect.True(play.Samus.Facing == Facing.Right && play.Samus.ArmBend is { Behind: true, From: null, Leans: true }, "and facing right the same");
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
