using Game.Settings;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Objects;

namespace Game.Tests.Glitches;

/// <summary>Checks of play begun again from a game saved in the gunship.</summary>
public sealed class GunshipLoadChecks
{
    /// <summary>
    /// A game saved in the gunship begins again with Samus on the ship, where the cartridge's load station for it puts
    /// her (1152,1088) and the view (1024,1024) (Classic's LoadStationPlacementDefinitions), and she stays standing there,
    /// not inside its hull (#3929). Play is entered as a load enters it: through the entry point the ship saves at, with
    /// Samus appearing there facing out (<see cref="Samus.Appear"/>, as a load's arrival has her appear).
    /// </summary>
    [Check]
    public void AGameSavedInTheGunshipBeginsAgainOnTheShip()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        play.RestartThrough(ship.SavesAt, Facing.Right);
        Samus samus = play.Samus;
        samus.Appear();
        Expect.Equal("1152,1088", $"{samus.Position.X.Whole},{samus.Position.Y.Whole}", "where she begins");
        Expect.Equal("1024,1024", $"{play.Session.Camera.Left},{play.Session.Camera.Top}", "where the view begins");

        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.Equal(1088, samus.Position.Y.Whole, "she stays on the ship, not falling into it");
        Expect.True(samus.IsOnGround, "she stands on the ship");
    }

    /// <summary>
    /// With the VISOR HUD, and play not held to the cartridge's, the gunship saves in play as she answers yes, its work
    /// shown meanwhile and no message after it; with TAS SYNC on its message tells of it, with no work shown, as on the
    /// cartridge.
    /// </summary>
    [Check]
    public void TheGunshipSavesInPlayWhereTheVisorTellsOfIt()
    {
        foreach (bool held in new[] { false, true })
        {
            using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right, tasSync: held);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Game.Settings.HudStyle.Visor });
            play.RestartThrough(play.Room.GetNode<Gunship>("Gunship").SavesAt, Facing.Right);
            Gunship ship = play.Room.GetNode<Gunship>("Gunship");
            play.Samus.Appear();
            for (int update = 0; update < 600 && play.Samus.State is AppearingState; update++)
                play.Step();
            play.Step(GameAction.Down);
            for (int update = 0; update < 1200 && play.Session.Mode is Engine.Core.PlayingMode; update++)
                play.Step();
            Expect.True(play.Session.Mode is Engine.Core.MessageBoxMode, $"TAS SYNC {held}: she is asked whether to save");
            for (int update = 0; update < 300 && play.Session.Mode is not Engine.Core.PlayingMode && ship.WorkDone is null; update++)
            {
                // The question looks at the buttons now and then: each press lasts through more than one look.
                if (update % 40 >= 20)
                    play.Step(GameAction.Confirm);
                else
                    play.Step();
            }

            // Where the visor tells of it the question alone stopped play, and the ship is at work in it.
            int worked = 0;
            float last = 0;
            for (; ship.WorkDone is { } done; worked++)
            {
                Expect.True(done >= last && play.Session.Mode is Engine.Core.PlayingMode, $"TAS SYNC {held}: it works on in play");
                last = done;
                play.Step();
            }

            Expect.Equal(held, worked == 0, $"TAS SYNC {held}: its work is shown for {worked} updates");
            Expect.Equal(held ? 0 : 1f, last, $"TAS SYNC {held}: how far it got");
        }
    }

    /// <summary>
    /// Samus taken aboard by a press of down: the hatch opens with its sound and closes over her with its sound,
    /// as the cartridge's ship queues sound 15h as it lowers her in (<c>$A2:AA8F</c>) (#4789).
    /// </summary>
    [Check]
    public void TheHatchSoundsAsItClosesOverSamusGoingAboard()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        play.RestartThrough(ship.SavesAt, Facing.Right);
        play.Samus.Appear();
        // She is taken aboard only standing: her appearing ends first.
        for (int update = 0; update < 600 && play.Samus.State is AppearingState; update++)
            play.Step();
        Expect.True(play.Samus.State is not AppearingState, "she has finished appearing");
        play.Session.Sounds.TakeAccepted();

        // The hatch's sounds only: the room's own may be heard meanwhile.
        var heard = new List<string>();
        void Listen() => heard.AddRange(play.Session.Sounds.TakeAccepted().Select(sound => sound.Sound)
            .Where(sound => sound == ship.Values.PadOpeningSound || sound == ship.Values.PadClosingSound));
        play.Step(GameAction.Down);
        Listen();
        for (int update = 0; update < 400 && !heard.Contains(ship.Values.PadClosingSound); update++)
        {
            play.Step();
            Listen();
        }

        Expect.Equal($"{ship.Values.PadOpeningSound},{ship.Values.PadClosingSound}", string.Join(",", heard), "the sounds of her going aboard");
    }
}
