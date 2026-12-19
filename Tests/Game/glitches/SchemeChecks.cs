using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Tests.Glitches;

/// <summary>
/// The control schemes mods give (#5088): GBA, the project's own; one that has Samus stand still to aim; one that moves about
/// the menus; and what keeps one that is wrong from being played with.
/// </summary>
public sealed class SchemeChecks
{
    private const string Aiming = """
        {
          "name": "AIM LOCK", "for": "physical", "code": "controls/aim.luau",
          "inputs": {
            "left": { "name": "mapping_left" }, "right": { "name": "mapping_right" }, "up": { "name": "mapping_up" },
            "jump": { "name": "mapping_jump" }, "aim": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
          }
        }
        """;

    private const string AimingCode = """
        local Scheme = {}
        function Scheme.step(self, inputs)
            if inputs.aim.pressed then
                self.locks = (self.locks or 0) + 1
            end
            return {
                left = inputs.left, right = inputs.right, up = inputs.up, jump = inputs.jump,
                stand_still = inputs.aim, angle_down = self.locks == 2,
            }
        end
        return Scheme
        """;

    /// <summary>A flat room to stand in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("schemes_floor", 32, 16, (_, row) => row >= 14);

    /// <summary>Play on the floor by the scheme <paramref name="scheme"/>, with the mod "made" holding <paramref name="files"/> beside the project's <paramref name="mods"/>.</summary>
    private static GlitchPlay Play(string scheme, (string Path, string Text)[]? files = null, params ProjectMod[] mods)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [.. mods, .. files is null ? [] : new[] { new ProjectMod("example") }], tasSync: false);
        if (files is not null)
            Install(play.Session, files);
        PlayerSettings.ControlStyle.Set(play.Session.Options.Settings, scheme);
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        // Until she stands: she is put a little above the floor.
        play.Steps(60);
        return play;
    }

    private static void Install(GameSession session, (string Path, string Text)[] files)
    {
        session.Mods.Install(folder =>
        {
            File.WriteAllText(Path.Combine(folder, "mod.json"), """{ "id": "made", "name": "Made", "version": "1.0.0", "game_versions": "1.0.0", "api": 1 }""");
            foreach ((string path, string text) in files)
                File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);
        });
        session.LayMods();
    }

    [Check]
    public void GbaIsOfferedAndItsWordsAreThere()
    {
        using GlitchPlay play = Play("gba", null, new ProjectMod("gba"));
        GameSession session = play.Session;
        Expect.Equal("CLASSIC MODERN gba", string.Join(' ', InstalledSchemes.Of(session).For(session, SchemeFor.Physical).Select(scheme => scheme.Name)), "the STYLE row steps through them");
        Expect.Equal("CLASSIC MODERN", string.Join(' ', InstalledSchemes.Of(session).For(session, SchemeFor.Touch).Select(scheme => scheme.Name)), "a touch screen's does not offer it");
        foreach (SchemeInput input in session.Schemes.Play.Inputs)
            Expect.True(session.Text.Has(input.Words), $"{input.Name} has no words");
        foreach (string item in new[] { "missile_tank", "super_missile_tank", "power_bomb_tank", "xray_scope", "grapple_beam" })
            Expect.True(session.Text.Has($"{item}_controls_gba"), $"the message of the {item} says nothing of GBA");

        PlayerSettings.TasSync.Set(session.Options.Settings, true);
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "under TAS SYNC the controls are CLASSIC's");
        PlayerSettings.TasSync.Set(session.Options.Settings, false);
        session.Mods.Switch("gba", on: false);
        session.LayMods();
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "with the mod off they are CLASSIC's");
        session.Mods.Switch("gba", on: true);
        session.LayMods();
        Expect.Equal("gba", session.Schemes.Play.Name, "and on again, its own again");
    }

    [Check]
    public void StandingStillTurnsHerAndAimsAndDoesNotWalkHer()
    {
        using GlitchPlay play = Play("aim", [("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        int at = play.Samus.Position.X.Whole;
        for (int update = 0; update < 30; update++)
            play.StepInputs("aim", "right", "up");
        Expect.Equal(at, play.Samus.Position.X.Whole, "she does not walk");
        Expect.True(play.Samus.State is StandingState, $"she stands, in {play.Samus.State.GetType().Name}");
        Expect.True(play.Samus.Input.IsHeld(Actions.AngleUp) && !play.Samus.Input.IsHeld(GameAction.Right), "she aims up the way she faces");
        for (int update = 0; update < 30; update++)
            play.StepInputs("aim", "left");
        Expect.Equal(Facing.Left, play.Samus.Facing, "the way behind her turns her");
        Expect.True(Math.Abs(play.Samus.Position.X.Whole - at) <= 4, $"and walks her nowhere: from {at} to {play.Samus.Position.X.Whole}");
        at = play.Samus.Position.X.Whole;
        for (int update = 0; update < 30; update++)
            play.StepInputs("left");
        Expect.True(play.Samus.Position.X.Whole < at - 20, "let go, she walks");

        // In the air she steers as ever; and what its code keeps is there on the next update.
        play.StepInputs();
        play.Steps(20);
        play.StepInputs("aim", "jump");
        Expect.True(play.Samus.Input.IsHeld(Actions.AngleDown), "the second lock was counted");
        for (int update = 0; update < 20; update++)
            play.StepInputs("aim", "jump", "right");
        Expect.True(play.Samus.Input.IsHeld(GameAction.Right), "in the air she steers");
    }

    [Check]
    public void EachSchemeKeepsButtonsOfItsOwn()
    {
        using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        GameSession session = play.Session;
        var mapping = new ButtonMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.True(mapping.Bind("missile", "key:Q"), "an item's button in CLASSIC");
        Expect.True(mapping.Bind("jump", "key:W"), "and the jump's");

        PlayerSettings.ControlStyle.Set(session.Options.Settings, "MODERN");
        Expect.Equal("Q", mapping.ButtonOf("missile"), "MODERN begins on the buttons the player has");
        Expect.True(mapping.Bind("jump", "key:E"), "its jump is bound again");
        Expect.False(mapping.Bind("jump", "key:Enter"), "no row takes Start's button");
        PlayerSettings.ControlStyle.Set(session.Options.Settings, "CLASSIC");
        Expect.Equal("W", mapping.ButtonOf("jump"), "and CLASSIC's is as it was");

        PlayerSettings.ControlStyle.Set(session.Options.Settings, "aim");
        Expect.Equal("left right up jump aim", string.Join(' ', mapping.Rows.Select(row => row.Input)), "a mod's rows are its inputs");
        Expect.Equal("AIM LOCK", mapping.Rows[^1].Words, "named as it says");
        Expect.Equal("F", mapping.ButtonOf("aim"), "on its standard button");
        Expect.Equal("W", mapping.ButtonOf("jump"), "and on the player's where the game has the input too");
        IReadOnlySet<string> given = session.Schemes.InputsGivenBy(new HashSet<string> { "key:F", "key:Left" });
        Expect.True(given.Contains("aim") && given.Contains("left") && given.Contains("menu_left"), $"the buttons give its inputs and the menus': {string.Join(' ', given)}");
        Expect.False(given.Contains("angle_down"), "and none it does not declare");
    }

    /// <summary>Play by <paramref name="scheme"/> with the ball, MORPH given V, and TAS SYNC as <paramref name="tasSync"/> says.</summary>
    private static GlitchPlay MorphPlay(string scheme, bool tasSync = false)
    {
        GlitchPlay play = Play(scheme);
        GameSession session = play.Session;
        var mapping = new ButtonMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.Equal("MORPH", mapping.Rows.Single(row => row.Input == "morph").Words, $"{scheme} has a MORPH row");
        Expect.Equal("", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "on no button");
        Expect.True(mapping.Bind("morph", "key:V"), "which the player may give it");
        Expect.Equal("key:V", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "and it keeps");
        PlayerSettings.TasSync.Set(session.Options.Settings, tasSync);
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        return play;
    }

    /// <summary>Plays <paramref name="updates"/> updates with <paramref name="held"/> held, each pressed on the first.</summary>
    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>Presses MORPH once and lets go for 20 updates.</summary>
    private static void PressMorph(GlitchPlay play)
    {
        Hold(play, 1, "morph");
        Hold(play, 20);
    }

    [Check]
    public void MorphRollsHerUpAndOutAtAPress()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Samus samus = play.Samus;
        PressMorph(play);
        Expect.True(samus.State is CrawlingState, $"a press rolls her up, and not into {samus.State.GetType().Name}");
        PressMorph(play);
        Expect.True(samus.State is CrouchingState, $"another out into a crouch, and not into {samus.State.GetType().Name}");
    }

    [Check]
    public void ClassicHasNoMorph()
    {
        using GlitchPlay play = Play("CLASSIC");
        GameSession session = play.Session;
        var mapping = new ButtonMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.False(mapping.Rows.Any(row => row.Input == "morph"), "CLASSIC is the cartridge's controls: it has no MORPH row");
        Expect.False(session.Schemes.Play.Inputs.Any(input => input.Name == "morph"), "and no MORPH input");
    }

    [Check]
    public void MorphRollsHerUpInTheAir()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Samus samus = play.Samus;
        Hold(play, 6, "jump");
        Expect.False(samus.IsOnGround, "she is in the air");
        Hold(play, 1, "morph");
        Hold(play, 6);
        Expect.False(samus.IsOnGround, "still in the air");
        Expect.True(samus.State is CrawlingState, $"a press rolls her up there too, and not into {samus.State.GetType().Name}");
        Hold(play, 60);
        Expect.True(samus.State is CrawlingState && samus.IsOnGround, "and she lands rolled up");
    }

    [Check]
    public void MorphDoesNothingWithoutTheBall()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        play.Samus.Inventory.Switch(Equipment.MorphBall, on: false);
        PressMorph(play);
        Expect.True(play.Samus.State is StandingState, $"she stands, and is not in {play.Samus.State.GetType().Name}");
    }

    [Check]
    public void MorphDoesNothingWithTasSync()
    {
        using GlitchPlay play = MorphPlay("MODERN", tasSync: true);
        PressMorph(play);
        Expect.True(play.Samus.State is StandingState, $"TAS SYNC plays CLASSIC, which has no MORPH: she stands, and is not in {play.Samus.State.GetType().Name}");
    }

    [Check]
    public void ResetToDefaultTakesMorphOffItsButton()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        GameSession session = play.Session;
        new ButtonMapping(session, () => session.Schemes.Play, keepsMenuDirections: false).Reset();
        Expect.Equal("", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "MORPH is on no button again");
    }

    /// <summary>Presses down once and lets go for 20 updates.</summary>
    private static void PressDown(GlitchPlay play)
    {
        Hold(play, 1, "down");
        Hold(play, 20);
    }

    /// <summary>Expects two presses of down, as on the cartridge, to crouch her and then roll her up.</summary>
    private static void ExpectDownTwiceRollsHerUp(GlitchPlay play, string why)
    {
        PressDown(play);
        Expect.True(play.Samus.State is CrouchingState, $"{why}: down crouches her, and not into {play.Samus.State.GetType().Name}");
        PressDown(play);
        Expect.True(play.Samus.State is CrawlingState, $"{why}: down again rolls her up, and not into {play.Samus.State.GetType().Name}");
    }

    [Check]
    public void DownRollsUpIsOnByDefaultAndChangesNothing()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Expect.False(PlayerSettings.DownNeverRollsUp.In(play.Session.Settings), "DOWN ROLLS UP is on by default");
        Expect.False(DownRollsUp.IsHeld(play.Session), "and not held, with MORPH on a button");
        Expect.True(DownRollsUp.Now(play.Session), "so down rolls her up");
        ExpectDownTwiceRollsHerUp(play, "on by default");
    }

    [Check]
    public void DownRollsUpOffKeepsHerCrouchedAndMorphRollsHerUp()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        PlayerSettings.DownNeverRollsUp.Set(play.Session.Options.Settings, true);
        Expect.False(DownRollsUp.IsHeld(play.Session), "MORPH is on a button, so DOWN ROLLS UP may be off");
        Samus samus = play.Samus;
        PressDown(play);
        Expect.True(samus.State is CrouchingState, $"down still crouches her from standing, and not into {samus.State.GetType().Name}");
        PressDown(play);
        Expect.True(samus.State is CrouchingState, $"down again keeps her crouched, and not in {samus.State.GetType().Name}");
        PressMorph(play);
        Expect.True(samus.State is CrawlingState, $"MORPH rolls her up, and not into {samus.State.GetType().Name}");
    }

    /// <summary>With DOWN ROLLS UP off, the Morph Ball's message names MORPH's button, not down pressed twice, which no longer rolls her up.</summary>
    [Check]
    public void TheMorphBallsMessageNamesMorphWhereDownRollsUpIsOff()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        GameSession session = play.Session;
        Expect.Equal("PRESS DOWN TWICE TO ROLL UP.", MorphBallsUse(session), "with DOWN ROLLS UP on, as the cartridge writes it");
        PlayerSettings.DownNeverRollsUp.Set(session.Options.Settings, true);
        Expect.True(MorphBallsUse(session).EndsWith(" TO ROLL INTO A BALL.", StringComparison.Ordinal), $"turned off, MORPH's button, and not \"{MorphBallsUse(session)}\"");

        static string MorphBallsUse(GameSession session)
        {
            MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
            WrittenMessage written = ItemMessages.Write(session, "morph_ball", lettering) ?? throw new InvalidOperationException("The Morph Ball has no written message.");
            string words = string.Concat(written.Lines[^1].Select(piece => piece.Words));
            lettering.Lay(written, session.Content).Free();
            return words;
        }
    }

    /// <summary>
    /// In a jump, down pressed twice, aiming her down and then again, rolls her up in the air, as on the cartridge; with DOWN
    /// ROLLS UP off it only aims her down, and MORPH rolls her up there.
    /// </summary>
    [Check]
    public void DownRollsUpOffKeepsHerOutOfTheBallInTheAir()
    {
        using (GlitchPlay on = MorphPlay("MODERN"))
            Expect.True(DownTwiceInAJumpRollsHerUp(on), "on by default, down twice in a jump rolls her up");

        using GlitchPlay off = MorphPlay("MODERN");
        PlayerSettings.DownNeverRollsUp.Set(off.Session.Options.Settings, true);
        Expect.False(DownTwiceInAJumpRollsHerUp(off), $"turned off, down twice in a jump leaves her in {off.Samus.State.GetType().Name}");
        Hold(off, 1, "jump", "morph");
        Expect.True(RollsUp(off.Samus), $"and MORPH rolls her up there, not into {off.Samus.State.GetType().Name}");

        static bool DownTwiceInAJumpRollsHerUp(GlitchPlay play)
        {
            Hold(play, 8, "jump");
            Hold(play, 1, "jump", "down");
            Hold(play, 4, "jump");
            Hold(play, 1, "jump", "down");
            Expect.False(play.Samus.IsOnGround, "she is still in the air");
            return RollsUp(play.Samus);
        }

        static bool RollsUp(Samus samus) => samus.State is CrawlingState || samus.State is ChangingPostureState { Then: CrawlingState };
    }

    [Check]
    public void DownRollsUpIsHeldOnWhereNothingElseRollsHerUpAndUnderTasSync()
    {
        using (GlitchPlay classic = Play("CLASSIC"))
        {
            classic.Samus.Inventory.Grant(Equipment.MorphBall);
            PlayerSettings.DownNeverRollsUp.Set(classic.Session.Options.Settings, true);
            Expect.True(DownRollsUp.IsHeld(classic.Session), "CLASSIC has no MORPH: DOWN ROLLS UP is held on");
            ExpectDownTwiceRollsHerUp(classic, "CLASSIC, with it set off");
        }

        using (GlitchPlay unbound = Play("MODERN"))
        {
            unbound.Samus.Inventory.Grant(Equipment.MorphBall);
            PlayerSettings.DownNeverRollsUp.Set(unbound.Session.Options.Settings, true);
            Expect.True(DownRollsUp.IsHeld(unbound.Session), "MODERN with MORPH on no button: DOWN ROLLS UP is held on");
            ExpectDownTwiceRollsHerUp(unbound, "MODERN with MORPH on no button, with it set off");
        }

        using GlitchPlay tasSync = MorphPlay("MODERN", tasSync: true);
        PlayerSettings.DownNeverRollsUp.Set(tasSync.Session.Options.Settings, true);
        Expect.True(DownRollsUp.IsHeld(tasSync.Session), "TAS SYNC holds DOWN ROLLS UP on");
        ExpectDownTwiceRollsHerUp(tasSync, "TAS SYNC, with it set off and MORPH on a button");
    }

    [Check]
    public void ASchemeMayMoveAboutTheMenusAndOneThatDoesNotLeavesThemTheGames()
    {
        const string Data = """
            {
              "name": "MENUS", "for": "physical", "code": "controls/menus.luau",
              "inputs": {
                "menu_up": { "name": "UP", "buttons": ["key:Up"] }, "menu_down": { "name": "DOWN", "buttons": ["key:Down"] },
                "menu_left": { "name": "LEFT", "buttons": ["key:Left"] }, "menu_right": { "name": "RIGHT", "buttons": ["key:Right"] },
                "confirm": { "name": "OK", "buttons": ["key:X"] }, "cancel": { "name": "NO", "buttons": ["key:Z"] }
              }
            }
            """;
        const string Code = """
            local Scheme = {}
            function Scheme.step(self, inputs)
                return { menu_up = inputs.menu_down, menu_down = inputs.menu_up, confirm = inputs.confirm, cancel = inputs.cancel }
            end
            return Scheme
            """;
        using GlitchPlay play = Play("menus", [("controls/menus.json", Data), ("controls/menus.luau", Code), ("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        GameSession session = play.Session;
        GameInput wanted = Wants(session, "menu_up", "pause");
        Expect.True(wanted.IsHeld(GameAction.MenuDown) && !wanted.IsHeld(GameAction.MenuUp), "the mod's own say goes");
        Expect.True(wanted.IsHeld(GameAction.Pause), "what it has no input for is the game's yet");
        PlayerSettings.ControlStyle.Set(session.Options.Settings, "aim");
        wanted = Wants(session, "menu_up");
        Expect.True(wanted.IsHeld(GameAction.MenuUp), "a scheme that says nothing of the menus leaves them the game's");
    }

    private static GameInput Wants(GameSession session, params string[] held) =>
        session.Schemes.IntentsOf(InputSample.None with { Down = held.ToHashSet(), Pressed = held.ToHashSet() });

    [Check]
    public void ASchemeWhoseCodeFailsStopsPlayOnceAndIsSetAside()
    {
        const string Failing = "local Scheme = {}\nfunction Scheme.step(self, inputs)\n\treturn { left = inputs.lef }\nend\nreturn Scheme\n";
        using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", Aiming), ("controls/aim.luau", Failing)]);
        GameSession session = play.Session;
        PlayerSettings.ControlStyle.Set(session.Options.Settings, "aim");
        play.StepInputs("left");
        Expect.True(session.Mode is ModFailureMode, $"play stops to say so, and is at {session.Mode.GetType().Name}");
        Expect.True(session.Mods.AllSetAside.Single() is { Mod: "made", File: "controls/aim.luau", Line: 3 } failure && failure.Problem!.Contains("lef", StringComparison.Ordinal),
            $"it is told where: {session.Mods.AllSetAside.Single()}");
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "the controls are the game's own");
        play.StepInputs();
        play.StepInputs("confirm");
        play.StepInputs();
        play.StepInputs();
        Expect.True(session.Mode is TitleMode, $"the screen is left by them, and play does not stop again: at {session.Mode.GetType().Name}");
    }

    [Check]
    public void ASchemeThatCannotBePlayedIsRefusedWithWhatIsWrong()
    {
        Refused("\"for\": \"physical\"", "\"for\": \"touch\"", "gives \"aim\" buttons");
        Refused("\"code\": \"controls/aim.luau\"", "\"code\": \"code/aim.luau\"", "which is not in controls/");
        Refused("\"pad:9\"", "\"mouse:9\"", "mouse:9");
        Refused("\"jump\": {", "\"menu_up\": {", "has inputs for the menus, and none for \"menu_down\"");

        static void Refused(string from, string to, string says)
        {
            string data = Aiming.Replace(from, to, StringComparison.Ordinal);
            Expect.True(data != Aiming, $"{from} is not in the scheme");
            using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", data), ("controls/aim.luau", AimingCode), ("code/aim.luau", AimingCode)]);
            PlayerSettings.ControlStyle.Set(play.Session.Options.Settings, "aim");
            play.StepInputs("left");
            ModFailure failure = play.Session.Mods.AllSetAside.SingleOrDefault() ?? throw new CheckFailedException($"a scheme with {to} is played");
            Expect.True(failure.Problem?.Contains(says, StringComparison.Ordinal) == true, $"with {to} it is told \"{failure.Problem}\"");
        }
    }

    [Check]
    public void ATouchModLaysItsOwnControlsAndIsPlayedByThem()
    {
        const string Data = """
            {
              "name": "ONE STICK", "for": "touch", "code": "controls/one.luau",
              "inputs": { "move": { "name": "", "kind": "stick" }, "leap": { "name": "LEAP" } },
              "screen": {
                "move": { "corner": "bottom_left", "at": { "x": 60, "y": 60 }, "size": 80 },
                "leap": { "corner": "bottom_right", "at": { "x": 40, "y": 50 }, "size": 60 }
              }
            }
            """;
        const string Code = """
            local Scheme = {}
            function Scheme.step(self, inputs)
                return { right = inputs.move.x > 0.5, left = inputs.move.x < -0.5, jump = inputs.leap }
            end
            return Scheme
            """;
        using GlitchPlay play = Play("CLASSIC", [("controls/one.json", Data.Replace("\"name\": \"\"", "\"name\": \"MOVE\"", StringComparison.Ordinal)), ("controls/one.luau", Code)]);
        GameSession session = play.Session;
        session.Options.Settings[PlayerSettings.TouchControls.Name] = "true";
        PlayerSettings.TouchScheme.Set(session.Options.Settings, "one");
        play.Steps(2);
        Engine.Ui.GameHud hud = ((PlayingMode)session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD.");
        var stick = hud.GetNode<Godot.Control>("TouchOverlay/move");
        Expect.Equal(new Godot.Vector2(80, 80), stick.Size, "it is as large as the mod says");
        Expect.Equal(new Godot.Vector2(60, session.Shown.Size.Y - 60), stick.Position + stick.Size / 2, "and stands where it says");
        int at = play.Samus.Position.X.Whole;
        play.TouchAt(stick, stick.Size / 2 + new Godot.Vector2(10, 0), 20);
        Expect.Equal(at, play.Samus.Position.X.Whole, "pulled a quarter of its reach, its code does nothing");
        play.TouchAt(stick, stick.Size / 2 + new Godot.Vector2(30, 0), 30);
        Expect.True(play.Samus.Position.X.Whole > at + 20, "pulled three quarters, she walks");

        // The player's layout is laid over the mod's as over the game's own (#5084).
        new TouchPlaceSetting("one", "leap").Set(session.Options.Settings, new Godot.Vector2I(100, 90), 80);
        play.Step();
        var leap = hud.GetNode<Godot.Control>("TouchOverlay/leap");
        Expect.Equal(new Godot.Vector2(80, 80), leap.Size, "as large as the player made it");
        Expect.Equal(session.Shown.Size - new Godot.Vector2(100, 90), leap.Position + leap.Size / 2, "and where they moved it");
    }

    [Check]
    public void APlayerOfGbaIsPutOnClassicAndToldOnce()
    {
        using var play = new GlitchPlay(GlitchRoom.ScenePath, PixelPosition.FromWhole(256, 176), Facing.Right, tasSync: false, first: static () => new TitleMode());
        GameSession session = play.Session;
        session.Options.Settings[PlayerSettings.ControlStyle.Name] = "GBA";
        play.Step();
        Expect.True(session.Mode is GbaMovedMode, $"they are told, and are at {session.Mode.GetType().Name}");
        Expect.Equal("CLASSIC", PlayerSettings.ControlStyle.In(session.Settings), "and play by CLASSIC");
        play.Step(GameAction.Confirm);
        play.Step();
        play.Step();
        Expect.True(session.Mode is TitleMode, $"once: then the title, and not {session.Mode.GetType().Name}");
    }

    /// <summary>
    /// The menus' L, R and SELECT are the controller's own (#5227): under GBA, whose own buttons play reads, with CLASSIC's L, R
    /// and SELECT on other buttons, the controller's L, R and Select still turn the pause screen's pages and give its other
    /// button, and the buttons CLASSIC's rows have do not.
    /// </summary>
    [Check]
    public void TheMenusLRAndSelectAreTheControllersOwnUnderAnyScheme()
    {
        using GlitchPlay play = Play("gba", null, new ProjectMod("gba"));
        GameSession session = play.Session;
        Expect.Equal("gba", session.Schemes.Play.Name, "play goes by GBA");
        session.Options.Bindings[Controls.L] = ["pad:7"];
        session.Options.Bindings[Controls.R] = ["pad:8"];
        session.Options.Bindings[Controls.Select] = ["pad:5"];
        string[] menus = [Actions.MenuPageLeft.Name, Actions.MenuPageRight.Name, Actions.MenuOther.Name];
        IReadOnlySet<string> own = session.Schemes.InputsGivenBy(new HashSet<string> { "pad:9", "pad:10", "pad:4" });
        Expect.True(menus.All(own.Contains), $"the controller's L, R and Select give the menus' L, R and SELECT: {string.Join(' ', own)}");
        IReadOnlySet<string> classic = session.Schemes.InputsGivenBy(new HashSet<string> { "pad:7", "pad:8", "pad:5" });
        Expect.False(menus.Any(classic.Contains), $"CLASSIC's buttons for them do not: {string.Join(' ', classic)}");
    }
}
