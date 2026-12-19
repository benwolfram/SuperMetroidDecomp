using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>CHARGE SAW (#4687): the charge's glow at the end of the arm cannon strikes what it touches.</summary>
public sealed class ChargeSawChecks
{
    /// <summary>
    /// Samus standing with the Charge Beam on, the attack held until the charge's glow is shown at her cannon, and a
    /// large Dessgeega (800), held off its own movement, put where the glow is. With CHARGE SAW on it takes her charged
    /// spin's 200 within half a second; with it off, and with it on but play held to the cartridge's (TAS SYNC), nothing.
    /// </summary>
    [Check]
    public void TheChargesGlowStrikesWhatItTouchesWithChargeSawOn()
    {
        foreach ((bool on, bool tasSync, int expected) in new[] { (true, false, 600), (false, false, 800), (true, true, 800) })
        {
            GlitchRoom room = GlitchRoom.Open("charge_saw", 16, 16, (_, row) => row >= 12);
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Left);
            play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = tasSync });
            play.Session.Configuration.Update<PlaySettings>(group => group with { ChargeSaw = on });
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            for (int update = 0; update < 20; update++)
                play.Step();
            for (int update = 0; update < 200 && samus.Flare is not { GlowShown: true }; update++)
                play.Step(GameAction.Attack);
            Expect.True(samus.Flare is { GlowShown: true }, $"on {on}, TAS SYNC {tasSync}: the charge's glow is shown");

            // Its edge reaches a little into the glow, a saw's width about the glow's point, and no further: its body
            // touching Samus would hurt her and knock the charge out of her hands.
            Enemy target = ResourceLoader.Load<PackedScene>("res://game/enemies/hopper/hopper.tscn").Instantiate<Enemy>();
            target.DataFile = "enemies/dessgeega_large.json";
            target.Position = PixelPosition.FromWhole(40, samus.FlarePoint.Y.Whole);
            Expect.True(play.Room.Spawn(target), "the Dessgeega placed");
            target.HoldOff(100_000);
            target.Position = PixelPosition.FromWhole(samus.FlarePoint.X.Whole - 6 + 3 - target.BodyHalfWidth, samus.FlarePoint.Y.Whole);
            for (int update = 0; update < 30 && target.Health.Current == 800; update++)
                play.Step(GameAction.Attack);
            Expect.Equal(expected, target.Health.Current, $"on {on}, TAS SYNC {tasSync}: the Dessgeega's health after the glow meets it");
        }
    }
}
