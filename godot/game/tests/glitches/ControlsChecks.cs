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
    private static GlitchPlay Standing(GlitchRoom room, string style)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 176), Facing.Right);
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, false);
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
    public void AutoRunHoldsTheRunButNotUnderTasSync()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        Expect.False(play.Samus.DashIsHeld, "with AUTO RUN off nothing holds the run");
        PlayerSettings.AutoRun.Set(play.Session.Options.Settings, true);
        Expect.True(play.Samus.DashIsHeld, "with AUTO RUN on the run is held for her");
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        Expect.False(play.Samus.DashIsHeld, "under TAS SYNC AUTO RUN is set aside");
    }

    [Check]
    public void ClassicItemButtonsToggleTheirItem()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        play.StepInputs(PlayInputs.Missile);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "the Missile's button selects Missiles");
        play.StepInputs();
        play.StepInputs(PlayInputs.SuperMissile);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "the Super Missile's button selects Super Missiles");
        play.StepInputs();
        play.StepInputs(PlayInputs.SuperMissile);
        Expect.Equal("", play.Samus.Selected, "pressed again it puts the beam back");
        play.StepInputs();
        play.StepInputs(PlayInputs.PowerBomb);
        Expect.Equal("", play.Samus.Selected, "the button of an item she has not does nothing");
    }

    [Check]
    public void ModernItemButtonsUseTheirItemAtOnce()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "MODERN");
        int before = play.Samus.Inventory.Amount(Amounts.Missiles);
        play.StepInputs(PlayInputs.Missile);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "the Missile's button puts Missiles in hand");
        for (int update = 0; update < 4; update++)
            play.StepInputs(PlayInputs.Missile);
        Expect.Equal(before - 1, play.Samus.Inventory.Amount(Amounts.Missiles), "and fires one at once");
        play.StepInputs();
        Expect.Equal("", play.Samus.Selected, "let go, the beam is back in hand");
        play.StepInputs(PlayInputs.Xray);
        Expect.True(play.Samus.Input.IsHeld(Actions.Run), "the X-ray's button holds the run, which the scope is used by");
        play.StepInputs();

        // Nothing to cycle through: item select and item cancel do nothing, and have no rows (#4455, #4456).
        string[] cycling = [Actions.ItemSelect.Name, Actions.ItemCancel.Name];
        play.StepInputs(cycling);
        Expect.Equal("", play.Samus.Selected, "item select chooses nothing");
        Expect.False(cycling.Any(ModernScheme.Instance.Has), "the Modern's Mapping page lists item select or cancel");
        Expect.True(cycling.All(ClassicScheme.Instance.Has), "the Classic's lists both");

        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        play.StepInputs(PlayInputs.Missile);
        Expect.False(play.Samus.Input.IsHeld(GameAction.Attack), "under TAS SYNC an item button fires nothing");
        Expect.Equal("", play.Samus.Selected, "under TAS SYNC an item button selects nothing");
    }

    [Check]
    public void AFaceButtonBoundBeforeIsNamedNothingUntilItIsBoundAgain()
    {
        GameText text = GameText.Read("the mapping's words", new Rebirth.Json.JsonReader(
            """{ "mapping_none": "NONE", "mapping_pad": "PAD {number}", "mapping_axis": "AXIS {number}" }"""));
        var options = new Options();
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:1"];
        Expect.Equal("", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "a face button bound before is blank");
        Expect.Equal("X", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: false), "its key is named as ever");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "face:0"];
        Expect.Equal("A", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "bound where it lies, it is named by its letter");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:9"];
        Expect.Equal("PAD 9", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "any other button is named by its number");
    }

    [Check]
    public void AnItemsMessageDrawsNothingForAFaceButtonBoundBefore()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "MODERN");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;

        Dictionary<string, List<string>> bound = session.Schemes.Mapping.Kept(ModernScheme.Instance);
        bound[PlayInputs.Grapple] = ["pad:9"];
        Expect.Equal(1, ButtonsDrawn(), "the grapple's button is drawn by its name");
        bound[PlayInputs.Grapple] = ["pad:1"];
        Expect.Equal(0, ButtonsDrawn(), "a face button bound before is drawn as nothing (#5046)");

        int ButtonsDrawn()
        {
            WrittenMessage written = ItemMessages.Write(session, "grapple_beam", lettering)
                ?? throw new InvalidOperationException("The grapple beam has no written message.");
            int drawn = written.Lines.Sum(line => line.Count(piece => piece.Drawn is not null));
            lettering.Lay(written, session.Content).Free();
            return drawn;
        }
    }

    /// <summary>
    /// The Morph Ball's message names the way to press as a word in the cartridge's box, as the cartridge writes it, with
    /// the CLASSIC and FLOATING HUDs, and draws it as an arrow on the visor with VISOR's; each message records which.
    /// </summary>
    [Check]
    public void TheMorphBallsDirectionIsAWordInTheBoxAndAnArrowOnTheVisor()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
        foreach (string style in new[] { PlayerSettings.ClassicHud, PlayerSettings.FloatingHud })
        {
            PlayerSettings.HudStyle.Set(session.Options.Settings, style);
            WrittenMessage written = Written();
            Expect.False(written.OnVisor, $"with the {style} HUD the message is in the cartridge's box");
            Expect.Equal("PRESS DOWN TWICE TO ROLL UP.", string.Concat(written.Lines[^1].Select(piece => piece.Words)), $"with the {style} HUD");
            Expect.True(written.Lines[^1].All(piece => piece.Picture.Length == 0), $"with the {style} HUD no arrow is drawn");
            lettering.Lay(written, session.Content).Free();
        }

        PlayerSettings.HudStyle.Set(session.Options.Settings, PlayerSettings.VisorHud);
        WrittenMessage onVisor = Written();
        Expect.True(onVisor.OnVisor, "with the VISOR HUD the message is on the visor");
        Expect.True(onVisor.Lines[^1].Any(piece => piece.Picture == lettering.GlyphOf("down")), "on the visor the way is its arrow");

        WrittenMessage Written() => ItemMessages.Write(session, "morph_ball", lettering)
            ?? throw new InvalidOperationException("The Morph Ball has no written message.");
    }

    [Check]
    public void TheReserveTanksMessageDrawsTheButtonTheMenusConfirmOn()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;

        // As an options file from before #4896 has it, whose player never chose it (#5046).
        session.Options.Bindings[GameAction.Confirm.Name] = ["key:X", "pad:0"];
        session.Options.Label(ControllerInput.IdOf(0), FaceLabels.PlayStation);
        int? played = Controllers.Played;
        Controllers.Played = 0;
        try
        {
            WrittenMessage written = ItemMessages.Write(session, "reserve_tank", lettering)
                ?? throw new InvalidOperationException("The reserve tank has no written message.");
            Expect.True(written.Lines.Any(line => line.Any(piece => piece.Picture.Length > 0 && piece.Picture == lettering.GlyphOf("cross"))),
                "the message draws the cross, which the menus confirm on");
        }
        finally
        {
            Controllers.Played = played;
        }
    }

    [Check]
    public void MappingBindsSwapsAndResets()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        Options options = play.Session.Options;
        var mapping = new ButtonMapping(play.Session, () => play.Session.Schemes.Play, keepsMenuDirections: false);
        try
        {
            // A button of another of the cartridge's controls swaps the two actions, as on the cartridge's page.
            string jumpControl = options.ControlOf(GameAction.Jump.Name), shotControl = options.ControlOf(GameAction.Attack.Name);
            Expect.True(mapping.Bind(GameAction.Attack.Name, options.Bindings[jumpControl][0]), "the shot takes the jump's button");
            Expect.Equal(jumpControl, options.ControlOf(GameAction.Attack.Name), "the shot is on the jump's control");
            Expect.Equal(shotControl, options.ControlOf(GameAction.Jump.Name), "and the jump on the one the shot left");

            // Start keeps its button.
            Expect.False(mapping.Bind(GameAction.Jump.Name, options.ButtonsOf(GameAction.Pause.Name)[0]), "no row takes Start's button");

            // A D-pad button given to an item button leaves the player's direction and stays the menus' (#4747); the
            // cartridge's own page gives no row a button of the menus' directions.
            Expect.True(mapping.Bind(PlayInputs.Xray, "pad:11"), "an item button takes the D-pad's up");
            Expect.False(options.ButtonsOf(GameAction.Up.Name).Contains("pad:11"), "the player's up gives it up");
            Expect.True(options.ButtonsOf(GameAction.MenuUp.Name).Contains("pad:11"), "the menus' up keeps it");
            Expect.False(new ButtonMapping(play.Session, () => ClassicScheme.Instance, keepsMenuDirections: true).Bind(GameAction.Jump.Name, "pad:12"), "the cartridge's page takes no button of the menus' directions");

            // A direction takes the stick alone, and the menus' direction has the stick as well as its own buttons.
            Expect.True(mapping.Bind(GameAction.Left.Name, "axis:0-"), "the player's left takes the stick");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(["axis:0-"]), "the player's left is the stick's alone");
            Expect.True(options.ButtonsOf(GameAction.MenuLeft.Name).SequenceEqual(["key:Left", "pad:13", "axis:0-"]), "the menus' left has its own and the stick");

            // An item button takes a button of the cartridge's controls, which the control gives up (#4457).
            string taken = options.Bindings[jumpControl][0];
            Expect.True(mapping.Bind(PlayInputs.Missile, taken), "an item button takes a button of the cartridge's controls");
            Expect.True(options.ButtonsOf(PlayInputs.Missile).SequenceEqual([taken]), "the item button has it");
            Expect.False(options.Bindings[jumpControl].Contains(taken), "and the control it was on gives it up");
            Expect.True(mapping.Bind(PlayInputs.Missile, "key:Q"), "an item button takes a free button");
            Expect.Equal("Q", mapping.ButtonOf(PlayInputs.Missile), "and shows it");
            Expect.True(mapping.Bind(PlayInputs.Grapple, "key:Q"), "another item button takes it from the first");
            Expect.Equal("NONE", mapping.ButtonOf(PlayInputs.Missile), "which is left with none");

            mapping.Reset();
            Expect.Equal(play.Session.Definition.StandardControls[GameAction.Attack.Name], options.ControlOf(GameAction.Attack.Name), "reset puts the shot back");
            Expect.Equal("NONE", mapping.ButtonOf(PlayInputs.Grapple), "and the item buttons back to none");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(Options.StandardBindings[GameAction.Left.Name]), "and the directions back to all of theirs");
        }
        finally
        {
            mapping.Reset();
        }
    }
}
