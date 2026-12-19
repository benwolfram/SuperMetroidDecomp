using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The controls over play on a touch screen (#4814): MODERN's stick turns Samus without moving her in its inner zone,
/// moves her in its middle and runs her in its outer, and its buttons and CLASSIC's are held by the fingers on them.
/// </summary>
public sealed class TouchChecks
{
    /// <summary>
    /// Asked to face left, held, while standing facing right, she turns as a tap of left turns her, the turn's own drift
    /// and nothing more, and stands: she does not walk.
    /// </summary>
    [Check]
    public void FacingTheWayBehindTurnsHerAsATapDoes()
    {
        (int tapped, _) = Turned(crouched: false, faced: false);
        (int faced, string state) = Turned(crouched: false, faced: true);
        Expect.Equal(tapped, faced, "she stands where a tap of left leaves her");
        Expect.Equal(nameof(StandingState), state, "she stands");
    }

    /// <summary>Asked to face left, held, while crouched facing right, she turns crouched as a tap of left turns her, and stays crouched.</summary>
    [Check]
    public void FacingTheWayBehindCrouchedTurnsHerAsATapDoes()
    {
        (int tapped, _) = Turned(crouched: true, faced: false);
        (int faced, string state) = Turned(crouched: true, faced: true);
        Expect.Equal(tapped, faced, "she crouches where a tap of left leaves her");
        Expect.Equal(nameof(CrouchingState), state, "she crouches");
    }

    /// <summary>
    /// Where Samus stands across, and in what state, after 30 updates turned left from facing right, standing or crouched:
    /// by face left held throughout, or by left tapped on the first; checking she faces left.
    /// </summary>
    private static (int X, string State) Turned(bool crouched, bool faced)
    {
        using GlitchPlay play = Play();
        play.Steps(10);
        if (crouched)
        {
            play.Step(GameAction.Down);
            play.Steps(10);
        }

        for (int update = 0; update < 30; update++)
            play.Step(faced ? [GameAction.FaceLeft] : update == 0 ? [GameAction.Left] : []);
        Expect.Equal(Rebirth.Shared.Facing.Left, play.Samus.Facing, "she faces left");
        return (play.Samus.Position.X.Whole, play.Samus.State.GetType().Name);
    }

    /// <summary>The stick's zones hold, by how far it is pulled: the inner turns and aims, the middle moves, the outer runs.</summary>
    [Check]
    public void TheSticksZonesTurnMoveAndRun()
    {
        Expect.Equal("", Names(Wanted(new Vector2(1, 0))), "pulled hardly at all, nothing");
        Expect.Equal("face_left", Names(Wanted(new Vector2(-8, 0))), "inner, left");
        Expect.Equal("face_left", Names(Wanted(new Vector2(-18, 0))), "inner, left, a fifth further out twice over (#4847, #4852)");
        Expect.Equal("angle_up,face_right", Names(Wanted(new Vector2(6, -6))), "inner, up and right");
        Expect.Equal("angle_down,face_left", Names(Wanted(new Vector2(-6, 6))), "inner, down and left");
        Expect.Equal("up", Names(Wanted(new Vector2(0, -9))), "inner, up");
        Expect.Equal("down", Names(Wanted(new Vector2(0, 9))), "inner, down");
        Expect.Equal("left", Names(Wanted(new Vector2(-22, 0))), "middle, left");
        Expect.Equal("right,up", Names(Wanted(new Vector2(15, -15))), "middle, up and right");
        Expect.Equal("left,run", Names(Wanted(new Vector2(-38, 0))), "outer, left");
    }

    /// <summary>
    /// On MODERN, a finger on the stick's middle zone moves her left, on its inner zone turns her, and on JUMP jumps; on
    /// CLASSIC, the d-pad held left moves her.
    /// </summary>
    [Check]
    public void FingersOnTheControlsHoldThem()
    {
        using GlitchPlay play = Play();
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchControls = true });
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchScheme = "MODERN" });
        play.Steps(10);

        Control stick = Overlay(play, "stick");
        Vector2 middle = stick.Size / 2;
        play.TouchAt(stick, middle + new Vector2(-8, 0), 30);
        Expect.Equal(Rebirth.Shared.Facing.Left, play.Samus.Facing, "the inner zone turned her left");
        Expect.Equal(Turned(crouched: false, faced: false).X, play.Samus.Position.X.Whole, "the inner zone turned her as a tap of left does, and did not walk her");
        Expect.True(play.Samus.State is StandingState, $"the inner zone left her standing, in {play.Samus.State.GetType().Name}");

        int turned = play.Samus.Position.X.Whole;
        play.TouchAt(stick, middle + new Vector2(-23, 0), 30);
        Expect.True(play.Samus.Position.X.Whole < turned, "the middle zone moved her left");

        play.Steps(20);
        int y = play.Samus.Position.Y.Whole;
        play.TouchAt(Overlay(play, "jump"), Overlay(play, "jump").Size / 2, 8);
        Expect.True(play.Samus.Position.Y.Whole < y, $"JUMP jumped her, in {play.Samus.State.GetType().Name}");

        play.Steps(120);
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchScheme = "CLASSIC" });
        play.Step();
        Control pad = Overlay(play, "pad");
        int before = play.Samus.Position.X.Whole;
        play.TouchAt(pad, pad.Size / 2 + new Vector2(20, 0), 30);
        Expect.True(play.Samus.Position.X.Whole > before, "the d-pad held right moved her right");
    }

    /// <summary>
    /// CLASSIC's buttons hold what the player has on their controls of the cartridge's until mapped (#4814): A the jump,
    /// and, mapped to DASH on the Touch Mapping page, A runs; B keeps the cartridge's.
    /// </summary>
    [Check]
    public void ClassicsButtonsHoldWhatTheyAreMappedTo()
    {
        using GlitchPlay play = Play();
        Engine.Configuration.IConfiguration settings = play.Session.Configuration;
        Expect.Equal(GameAction.Jump.Name, settings.Get<ControlSettings>().TouchActionOf(play.Session.Options, Controls.A), "A jumps until mapped");
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls.WithTouchMapping(Controls.A, Actions.Run.Name));
        Expect.Equal(Actions.Run.Name, settings.Get<ControlSettings>().TouchActionOf(play.Session.Options, Controls.A), "A runs, mapped to DASH");
        Expect.Equal(Actions.Run.Name, settings.Get<ControlSettings>().TouchActionOf(play.Session.Options, Controls.B), "B keeps the cartridge's dash");
    }

    /// <summary>
    /// A finger that came onto the stick still pulls it once it has slid far off it without letting go (#4846): all the
    /// way, so she runs.
    /// </summary>
    [Check]
    public void AFingerSlidOffTheStickStillPullsIt()
    {
        using GlitchPlay play = Play();
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchControls = true });
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchScheme = "MODERN" });
        play.Steps(10);
        Control stick = Overlay(play, "stick");
        int x = play.Samus.Position.X.Whole;
        play.TouchAt(stick, stick.Size / 2 + new Vector2(-20, 0), 2);
        play.TouchAt(stick, stick.Size / 2 + new Vector2(-200, 0), 40);
        Expect.True(play.Samus.Position.X.Whole < x - 40, $"slid off the stick, the finger still moved her left, from {x} to {play.Samus.Position.X.Whole}");
        Expect.True(play.Samus.Input.IsHeld(Actions.Run), "and all the way: she runs");
    }

    /// <summary>
    /// With the touch controls' jump, a fresh jump spinning toward a wall within reach jumps off it, turned from it, with
    /// no press of the way away to ready the spin (#4853); with a button's, the same presses spin on, as on the cartridge.
    /// </summary>
    [Check]
    public void WithTouchControlsAJumpSpinningTowardAWallJumpsOffIt()
    {
        using (GlitchPlay touched = SpunAtWall(touch: true))
        {
            Expect.True(touched.Samus is { State: WallJumpingState, Facing: Rebirth.Shared.Facing.Left },
                "with the touch controls, she jumped off the wall, facing from it");
        }

        using GlitchPlay untouched = SpunAtWall(touch: false);
        Expect.False(untouched.Samus.State is WallJumpingState, "without them, she spun on");
    }

    /// <summary>
    /// For 300 ms (18 updates) after the touch controls' wall jump, the way away from the wall is held for her though the
    /// way toward it is held (#4854): she goes on away from it. Then the player's own hold steers her again.
    /// </summary>
    [Check]
    public void TheTouchWallJumpHoldsTheWayAwayFor300Ms()
    {
        using GlitchPlay play = SpunAtWall(touch: true);
        int launched = play.Samus.Position.X.Whole;
        for (int update = 0; update < 18; update++)
        {
            play.Step(GameAction.Right, GameAction.Jump);
            Expect.True(play.Samus.Input.IsHeld(GameAction.Left) && !play.Samus.Input.IsHeld(GameAction.Right),
                $"update {update + 1} after the launch, the way away is held for her");
        }

        Expect.True(play.Samus.Position.X.Whole < launched - 8, $"she went on away from the wall: from {launched} to {play.Samus.Position.X.Whole}");
        play.Step(GameAction.Right, GameAction.Jump);
        Expect.True(play.Samus.Input.IsHeld(GameAction.Right) && !play.Samus.Input.IsHeld(GameAction.Left), "after 300 ms, the player's hold steers her");
    }

    /// <summary>
    /// Samus run at a wall, spun into a jump toward it, and, once near it, her jump pressed again with the way toward it
    /// held throughout: the play as the press has been played, with the touch controls or without.
    /// </summary>
    private static GlitchPlay SpunAtWall(bool touch)
    {
        const int Wall = 24 * 16;
        var play = new GlitchPlay(GlitchRoom.Open("wall", 32, 16, (column, row) => row == 12 || column == 24), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        play.Steps(5);
        for (int update = 0; update < 60 && play.Samus.Position.X.Whole < Wall - 70; update++)
            play.Step(GameAction.Right);
        // Spun into the wall: carried until it stops her.
        for (int update = 0; update < 60 && play.Samus.Position.X.Whole < Wall - 12; update++)
            play.Step(GameAction.Right, GameAction.Jump);
        play.Step(GameAction.Right);
        Expect.True(play.Samus.State is SpinJumpingState, $"she spins at the wall, in {play.Samus.State.GetType().Name} at {play.Samus.Position}");
        play.Step(touch ? [GameAction.Right, GameAction.Jump, Actions.EasyWallJump] : [GameAction.Right, GameAction.Jump]);
        return play;
    }

    /// <summary>
    /// MODERN's SHOT uses what is in her hand (#4858): with the X-ray scope, the run, so that held at rest it opens the
    /// scope; with the beam, the shot.
    /// </summary>
    [Check]
    public void ModernShotHoldsTheXrayScopeWhileItIsInHand()
    {
        using GlitchPlay play = Play();
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchControls = true });
        play.Steps(5);
        Control shot = Overlay(play, "shot");
        play.TouchAt(shot, shot.Size / 2, 1);
        Expect.True(play.Samus.Input.IsHeld(GameAction.Attack) && !play.Samus.Input.IsHeld(Actions.Run), "with the beam in hand, SHOT shoots");

        play.Steps(20);
        play.Samus.Inventory.Grant(Equipment.XrayScope);
        play.Samus.Select(Equipment.XrayScope);
        play.Steps(2);
        play.TouchAt(shot, shot.Size / 2, 1);
        Expect.True(play.Samus.Input.IsHeld(Actions.Run) && !play.Samus.Input.IsHeld(GameAction.Attack), "with the scope in hand, SHOT holds the run");
        play.TouchAt(shot, shot.Size / 2, 10);
        Expect.True(play.Samus.State is XrayState, $"held, it opened the scope, in {play.Samus.State.GetType().Name}");
    }

    /// <summary>
    /// What would lie under a touch control, as the weapon readout in the bottom right does under SHOT, is raised clear
    /// of every control; what lies under none is left where it is, and so is everything while the controls are hidden.
    /// </summary>
    [Check]
    public void WhatWouldLieUnderAControlIsRaisedClearOfThem()
    {
        using GlitchPlay play = Play();
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchControls = true });
        play.Steps(5);
        Control shot = Overlay(play, "shot");
        var overlay = (TouchOverlay)shot.GetParent();
        var under = new Rect2I((Vector2I)shot.Position.Floor(), new Vector2I(20, 20));
        Rect2I raised = overlay.Clear(under);
        Expect.Equal(under.Position.X, raised.Position.X);
        Expect.True(raised.Position.Y < under.Position.Y, $"raised from {under.Position.Y}, to {raised.Position.Y}");
        foreach (Control control in overlay.GetChildren().OfType<Control>())
            Expect.False(raised.Intersects(new Rect2I((Vector2I)control.Position.Floor(), (Vector2I)control.Size.Ceil())), $"clear of {control.Name}");

        var free = new Rect2I(-10, -10, 4, 4);
        Expect.Equal(free, overlay.Clear(free));
        play.Session.Configuration.Update<Game.Settings.ControlSettings>(controls => controls with { TouchControls = false });
        play.Steps(2);
        Expect.Equal(under, overlay.Clear(under));
    }

    /// <summary>Until the player sets the scheme, the touch controls are MODERN (#4839).</summary>
    [Check]
    public void ModernIsTheSchemeUntilSet() =>
        Expect.Equal(ModernScheme.Called, new Game.Settings.ControlSettings().TouchScheme);

    /// <summary>
    /// On the screen the controls are moved on (#5084), a finger drags one, and its handle makes it larger, the corner across
    /// staying; left by BACK, play has it there and so large, and the others where they were.
    /// </summary>
    [Check]
    public void AControlDraggedAndResizedStandsSoOverPlay()
    {
        foreach ((string scheme, string moved, string other) in new[] { ("MODERN", "jump", "shot"), ("CLASSIC", Controls.A, "pad") })
        {
            using GlitchPlay play = Layout(scheme);
            Rect2 left = Laid(play, other).GetRect(), before = Laid(play, moved).GetRect();
            DragFrom(play, before.GetCenter(), new Vector2(-60, -40));
            Rect2 dragged = Laid(play, moved).GetRect();
            Expect.Equal(new Rect2(before.Position + new Vector2(-60, -40), before.Size), dragged, $"{scheme}: dragged");

            DragFrom(play, Handle(play), new Vector2(-20, -20));
            Rect2 larger = Laid(play, moved).GetRect();
            Expect.Equal(dragged.Size + new Vector2(20, 20), larger.Size, $"{scheme}: made larger");
            Expect.Equal(dragged.End, larger.End, $"{scheme}: the corner across stays");

            play.PointAt(play.Session.Mode.GetNode<Control>("Screen/Back"), press: true);
            Expect.True(play.Session.Mode is PlayingMode, $"{scheme}: BACK leaves, to {play.Session.Mode.GetType().Name}");
            play.Step();
            Expect.Equal(larger, Overlay(play, moved).GetRect(), $"{scheme}: over play");
            Expect.Equal(left, Overlay(play, other).GetRect(), $"{scheme}: the other as it was");
        }
    }

    /// <summary>A control dragged past the display's edge stays whole on it, and one made as small as can be still holds its words (#5084).</summary>
    [Check]
    public void AControlStaysWholeOnTheDisplayAndNoSmallerThanItsWords()
    {
        using GlitchPlay play = Layout("MODERN");
        Control jump = Laid(play, "jump");
        DragFrom(play, jump.GetRect().GetCenter(), new Vector2(-1000, -1000));
        Expect.Equal(Vector2.Zero, jump.Position, "in the corner it was dragged past");
        DragFrom(play, Handle(play), new Vector2(1000, 1000));
        Expect.Equal(play.Session.Shown.Size.Y, (int)jump.Size.Y, "as large as the display is tall");
        Expect.True(new Rect2(Vector2.Zero, play.Session.Shown.Size).Encloses(jump.GetRect()), $"and whole on it: {jump.GetRect()}");
        DragFrom(play, Handle(play), new Vector2(-1000, -1000));
        Expect.True(jump.Size.X >= jump.GetNode<Label>("Words").Text.Length * OptionsMenuLook.CellWidth, $"its words fit in it, {jump.Size.X} wide");
    }

    /// <summary>
    /// RESET TO DEFAULT on the screen the controls are moved on (#5084) puts each of the scheme's back where it was at first, as
    /// large, and over play too; what the player changed of another scheme's stays.
    /// </summary>
    [Check]
    public void ResetPutsTheSchemesControlsBack()
    {
        using GlitchPlay play = Layout("MODERN");
        play.Session.Configuration.Update<ControlSettings>(controls => controls.WithTouchPlace("CLASSIC", Controls.A, new Vector2I(100, 100), 40));
        Rect2 jump = Laid(play, "jump").GetRect(), shot = Laid(play, "shot").GetRect();
        DragFrom(play, shot.GetCenter(), new Vector2(-40, -60));
        DragFrom(play, jump.GetCenter(), new Vector2(-60, -40));
        DragFrom(play, Handle(play), new Vector2(-20, -20));
        Expect.True(Laid(play, "jump").GetRect() != jump && Laid(play, "shot").GetRect() != shot, "both were changed");

        play.PointAt(play.Session.Mode.GetNode<Control>("Screen/Reset"), press: true);
        Expect.True(play.Session.Mode is TouchLayoutMode, "the screen stays");
        Expect.Equal(jump, Laid(play, "jump").GetRect(), "JUMP as it was at first");
        Expect.Equal(shot, Laid(play, "shot").GetRect(), "SHOT as it was at first");
        Expect.True(play.Session.Configuration.Get<ControlSettings>().TouchPlaceOf("CLASSIC", Controls.A) is not null, "CLASSIC's change stays");

        play.PointAt(play.Session.Mode.GetNode<Control>("Screen/Back"), press: true);
        play.Step();
        Expect.Equal(jump, Overlay(play, "jump").GetRect(), "over play");
    }

    /// <summary>The stick's zones grow with it (#5084): half as large again, the pull that only turned her turns her yet at half as far again, and the one that moved her moves her.</summary>
    [Check]
    public void TheSticksZonesGrowWithIt()
    {
        using GlitchPlay play = Play();
        play.Session.Configuration.Update<ControlSettings>(controls => controls.WithTouchPlace("MODERN", "stick", new Vector2I(90, 90), 132) with { TouchControls = true, TouchScheme = "MODERN" });
        play.Steps(10);
        Control stick = Overlay(play, "stick");
        Expect.Equal(new Vector2(132, 132), stick.Size, "half as large again");
        play.TouchAt(stick, stick.Size / 2 + new Vector2(-27, 0), 30);
        Expect.True(play.Samus is { State: StandingState, Facing: Rebirth.Shared.Facing.Left }, $"27 pixels, which moved her before, only turn her: in {play.Samus.State.GetType().Name}");
        int turned = play.Samus.Position.X.Whole;
        play.TouchAt(stick, stick.Size / 2 + new Vector2(-35, 0), 30);
        Expect.True(play.Samus.Position.X.Whole < turned, "35 move her");
        Expect.False(play.Samus.Input.IsHeld(Actions.Run), "and do not run her");
    }

    /// <summary>The screen the touch controls are moved on, with <paramref name="scheme"/> chosen, over play at the Landing Site.</summary>
    private static GlitchPlay Layout(string scheme)
    {
        const string Scene = "rooms/crateria/landing_site.room";
        PixelPosition at = PixelPosition.FromWhole(1152, 1088);
        var play = new GlitchPlay(Scene, at, Rebirth.Shared.Facing.Left, tasSync: false,
            first: () => new TouchLayoutMode(new PlayingMode(Scene, new Engine.World.RoomEntry("", PixelVelocity.Zero, Rebirth.Shared.Facing.Left) { At = at })));
        play.Session.Configuration.Update<ControlSettings>(controls => controls with { TouchControls = true, TouchScheme = scheme });
        play.Step();
        return play;
    }

    /// <summary>The control named <paramref name="name"/> on the screen the controls are moved on.</summary>
    private static Control Laid(GlitchPlay play, string name) => play.Session.Mode.GetNode<Control>($"Screen/Controls/{name}");

    private static Vector2 Handle(GlitchPlay play) => play.Session.Mode.GetNode<ResizeHandle>("Screen/Handle").At;

    /// <summary>A finger put down at <paramref name="from"/> on the display, dragged <paramref name="by"/> and let go.</summary>
    private static void DragFrom(GlitchPlay play, Vector2 from, Vector2 by)
    {
        foreach (Vector2 at in new[] { from, from + by })
            play.Session.Step(new GameInput([], [], touches: [new Touch(0, (Vector2I)at.Floor())]));
        play.Step();
    }

    /// <summary>Play on a floor, Samus standing on it facing right.</summary>
    private static GlitchPlay Play() =>
        new(GlitchRoom.Open("touch", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);

    /// <summary>The control over play named <paramref name="name"/>.</summary>
    private static Control Overlay(GlitchPlay play, string name)
    {
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        return hud.GetNode<Control>($"TouchOverlay/{name}");
    }

    /// <summary>What MODERN's stick wants pulled by <paramref name="pixels"/> of the game's, at the size it stands at first.</summary>
    private static IEnumerable<GameAction> Wanted(Vector2 pixels) => ModernTouchScheme.WantedBy(pixels / 44);

    /// <summary>The names of <paramref name="actions"/>, in order of their names.</summary>
    private static string Names(IEnumerable<GameAction> actions) => string.Join(",", actions.Select(action => action.Name).Order(StringComparer.Ordinal));
}
