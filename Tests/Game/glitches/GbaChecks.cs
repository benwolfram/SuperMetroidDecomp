using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// The project's GBA mod (#4694, #4695): one button to aim by and one to have the missiles ready, as Metroid Fusion and Zero
/// Mission have them, each played by the scheme's own inputs.
/// </summary>
public sealed class GbaChecks
{
    /// <summary>A long flat room with a wall at its right end.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("gba_floor", 64, 16, (column, row) => row >= 14 || column >= 40);

    /// <summary>Play by the GBA mod, standing at <paramref name="x"/> with ten of each ammunition and the ball.</summary>
    private static GlitchPlay Play(int x = 256)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(x, 176), Facing.Right, projectMods: [new ProjectMod("gba")], tasSync: false);
        play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "gba" });
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        play.Samus.Inventory.Grant(Equipment.MorphBall);
        play.Samus.Inventory.Grant(Equipment.Bombs);

        // Until she stands: she is put a little above the floor.
        Hold(play, 60);
        return play;
    }

    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>Curls her into the ball, as two presses of down do.</summary>
    private static void Curl(GlitchPlay play)
    {
        foreach (int _ in new[] { 1, 2 })
        {
            Hold(play, 1, "down");
            Hold(play, 20);
        }

        Expect.True(play.Samus.State is CrawlingState, $"she is in the ball, and not in {play.Samus.State.GetType().Name}");
    }

    [Check]
    public void ArmHasTheMissilesOutWithNothingChosen()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Expect.Equal("", samus.Selected, "nothing is in her hand");
        Expect.Equal(Amounts.Missiles, samus.ShownSelected, "the HUD shows what ARM would have out");
        Hold(play, 2, "ready");
        Expect.Equal(Amounts.Missiles, samus.Selected, "ARM has the missiles out");
        Hold(play, 4, "ready", "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.Missiles), "and the shot fires one");
        Hold(play, 1);
        Expect.Equal("", samus.Selected, "let go, they are away");
        Hold(play, 1, "item_select");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownSelected, "ITEM SELECT changes to the Super Missiles");
        Expect.Equal("", samus.Selected, "and has them out no more than the others");
        Hold(play, 1, "ready");
        Hold(play, 1, "ready", "item_select");
        Expect.Equal(Amounts.Missiles, samus.Selected, "with ARM held it changes what is out");
        Hold(play, 1, "ready");
        samus.Inventory.Spend(Amounts.Missiles, 9);
        Hold(play, 1, "ready");
        Expect.Equal(Amounts.SuperMissiles, samus.Selected, "with none of one kind left ARM has the other out");
        samus.Inventory.Spend(Amounts.SuperMissiles, 10);
        Hold(play, 2, "ready");
        Expect.Equal("", samus.Selected, "and with none of either, nothing");
        Expect.Equal("", samus.ShownSelected, "nor does the HUD show any");
    }

    [Check]
    public void ArmHasThePowerBombsOutInTheBall()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Curl(play);
        Hold(play, 2, "attack");
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Bomb).Count, "the shot alone lays a bomb");
        Hold(play, 120);
        Curl(play);
        Hold(play, 2, "ready");
        Expect.Equal(Amounts.PowerBombs, samus.Selected, "ARM has the Power Bombs out");
        Hold(play, 2, "ready", "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "and the shot lays one");
        Hold(play, 1);
        Expect.Equal("", samus.Selected, "let go, they are away");
    }

    [Check]
    public void AimKeepsTheDiagonalLastAskedFor()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 2, "aim");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "AIM aims up first");
        Hold(play, 10, "aim", "down");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "down has it aim down");
        Expect.True(samus.State is StandingState, $"and does not crouch her, as she is in {samus.State.GetType().Name}");
        Hold(play, 10, "aim");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "which stays with down let go");
        Hold(play, 10, "aim", "down");
        Expect.True(samus.State is CrouchingState, $"down again crouches her, as she is in {samus.State.GetType().Name}");
        Hold(play, 2, "aim");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "aiming down yet");
        Hold(play, 10, "aim", "up");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "up has her aim up");
        Expect.True(samus.State is CrouchingState, $"and does not stand her up, as she is in {samus.State.GetType().Name}");
        Hold(play, 2, "aim");
        Hold(play, 10, "aim", "up");
        Expect.True(samus.State is StandingState, $"up again stands her up, as she is in {samus.State.GetType().Name}");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "aiming up diagonally, and not straight up");
        Hold(play, 2);
        Expect.Equal(Aim.Forward, samus.Aim, "let go, she aims ahead");
        Hold(play, 2, "aim", "down");
        Hold(play, 2);
        Hold(play, 2, "aim");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "and AIM begins at up again");

        Hold(play, 30, "aim", "right");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"she runs aiming: {samus.State.GetType().Name}, {samus.Aim}");
        Hold(play, 10, "aim", "right", "down");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalDown, $"and changes it as she runs: {samus.State.GetType().Name}, {samus.Aim}");

        Hold(play, 10);
        Hold(play, 10, "jump", "aim");
        Hold(play, 2, "jump", "aim", "down");
        Expect.True(samus.State is JumpingState && samus.Aim == Aim.DiagonalDown, $"in the air down changes it too, and aims her no other way: {samus.State.GetType().Name}, {samus.Aim}");
    }

    [Check]
    public void SheRunsUnaskedAndWalksWhileWalkIsHeld()
    {
        int Reached(params string[] held)
        {
            using GlitchPlay play = Play();
            Hold(play, 60, ["right", .. held]);
            return play.Samus.Position.X.Whole;
        }

        int ran = Reached(), walked = Reached("run");
        Expect.True(ran > walked + 20, $"she ran to {ran}, and walked to {walked}");

        using GlitchPlay play = Play();
        play.Session.Configuration.Update<ControlSettings>(group => group with { Moonwalk = true });
        Hold(play, 30, "right");
        Hold(play, 10, "right", "down");
        Expect.True(play.Samus.State is RunningState && play.Samus.Aim == Aim.DiagonalDown, $"down pressed as she runs aims: {play.Samus.State.GetType().Name}, {play.Samus.Aim}");
        Hold(play, 10);
        Hold(play, 4, "attack");
        Hold(play, 20, "attack", "left");
        Expect.True(play.Samus.Facing == Facing.Left && play.Samus.State is RunningState, $"she turns and never moonwalks, MOONWALK on: {play.Samus.Facing}, {play.Samus.State.GetType().Name}");
    }

    [Check]
    public void ABoostIsStoredAsTheWayIsLetGoWithDownHeld()
    {
        foreach (string[] with in new string[][] { [], ["aim"] })
        {
            using GlitchPlay play = Play(32);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.SpeedBooster);
            for (int update = 0; update < 200 && !samus.IsBoosting; update++)
                Hold(play, 1, "right");
            Expect.True(samus.IsBoosting, $"she boosts with no run held, and stands at {samus.Position.X.Whole}");
            Hold(play, 3, ["right", "down", .. with]);
            Expect.True(samus.State is RunningState && samus.IsBoosting, $"down with the way held leaves her running, and not in {samus.State.GetType().Name}");
            Hold(play, 3, ["down", .. with]);
            Expect.True(samus.HasStoredShine, $"the way let go with down held stores the shine, with {string.Join('+', with)}");
        }

        using GlitchPlay plain = Play();
        Hold(plain, 20, "right");
        Hold(plain, 3, "right", "down");
        Hold(plain, 3, "down");
        Expect.True(plain.Samus.State is not CrouchingState, "with no boost it does not crouch her");
    }

    [Check]
    public void TheXrayScopeAndTheGrappleBeamHaveButtonsOfTheirOwn()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.Grant(Equipment.GrappleBeam);
        Hold(play, 10, "xray");
        Expect.True(samus.State is XrayState, $"X-RAY held looks through the scope, and is not in {samus.State.GetType().Name}");
        Hold(play, 60);
        Hold(play, 4, "grapple");
        Expect.True(samus.LineIsOut, "GRAPPLE fires the grapple beam");
        Hold(play, 30);
        Expect.Equal("", samus.Selected, "let go, nothing is in her hand");
    }

    [Check]
    public void ASpinGoesOnWithAimHeldAndAShotOutOfItLeavesAsAimed()
    {
        foreach ((string[] held, int across, int down) in new (string[], int, int)[]
        {
            (["right"], 1, 0), (["right", "aim"], 1, -1), (["right", "up"], 1, -1), (["right", "down"], 1, 1), (["up"], 0, -1),
        })
        {
            using GlitchPlay play = Play(128);
            Samus samus = play.Samus;
            string label = string.Join('+', held);
            Hold(play, 20, "right");
            Hold(play, 12, "right", "jump");
            Expect.True(samus.State is SpinJumpingState, $"{label}: she spins, and is not in {samus.State.GetType().Name}");
            if (held.Contains("aim"))
            {
                Hold(play, 6, "right", "aim");
                Expect.True(samus.State is SpinJumpingState, $"{label}: AIM leaves her spinning, jump let go or not, and not in {samus.State.GetType().Name}");
            }

            for (int update = 0; update < 4 && samus.Weapons.LiveOf(Arsenal.Beam).Count == 0; update++)
                Hold(play, 1, ["jump", "attack", .. held]);
            Projectile shot = samus.Weapons.LiveOf(Arsenal.Beam).Single();
            Expect.Equal((across, down), (Math.Sign(shot.Velocity.X.ToNumber()), Math.Sign(shot.Velocity.Y.ToNumber())), $"{label}: the way the shot leaves");
        }
    }

    [Check]
    public void TheFourButtonsOfACrystalFlashStartOne()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.Energy, 99);
        samus.Inventory.Restore(Amounts.Energy, 49);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 11);
        samus.Inventory.Fill(Amounts.PowerBombs);
        Curl(play);
        samus.Inventory.Spend(Amounts.Energy, samus.Inventory.Amount(Amounts.Energy) - 49);
        Hold(play, 2, "ready", "aim", "down");
        for (int update = 0; update < 600 && samus.State is not CrystalFlashState; update++)
            Hold(play, 1, "ready", "aim", "down", "attack");
        Expect.True(samus.State is CrystalFlashState, $"AIM, ARM, DOWN and SHOT held start a crystal flash, and not {samus.State.GetType().Name}");
    }

    [Check]
    public void ItemSelectWithAFullChargeLetsLooseTheBeamsAttack()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ChargeBeam);
        samus.Inventory.Grant(Equipment.IceBeam);
        Hold(play, 60, "attack");
        Hold(play, 1, "attack", "item_select");
        Expect.Equal(10, samus.Inventory.Amount(Amounts.PowerBombs), "a charge not full lets nothing loose");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownSelected, "and the missiles change");
        Expect.True(samus.Weapons.ChargedFor > 60, $"with the charge kept: {samus.Weapons.ChargedFor}");
        Hold(play, 100, "attack");
        Hold(play, 1, "attack", "item_select");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "a full one spends a Power Bomb");
        Expect.Equal(4, play.Room.Projectiles.OfType<SpecialAttack>().Count(), "and the attack's four lights are out");
        Hold(play, 1, "attack");
        Expect.Equal("", samus.Selected, "with nothing left in her hand");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownSelected, "and the missiles as they were");
    }

    [Check]
    public void APlayerOfTheFirstVersionHasTheNewInputsOnTheirButtons()
    {
        using GlitchPlay play = Play();
        GameSession session = play.Session;
        session.Options.SchemeBindings["gba"] = new()
        {
            ["jump"] = ["key:W"], ["angle_up"] = ["key:D", "pad:10"], ["angle_down"] = ["key:F", "pad:9"], ["item_cancel"] = ["key:S", "face:2"], ["arm"] = ["key:E", "axis:5+"],
        };
        InputMapping mapping = session.Schemes.Mapping;
        string Of(string input) => string.Join(' ', mapping.ButtonsOf(session.Schemes.Play, input));
        Expect.Equal("key:W", Of("jump"), "the jump is where the player had it");
        Expect.Equal("key:F pad:9", Of("aim"), "AIM");
        Expect.Equal("key:D pad:10", Of("ready"), "ARM");
        Expect.Equal("key:S face:2", Of("xray"), "the X-ray scope");
        Expect.Equal("key:E axis:5+", Of("grapple"), "the grapple beam");
    }

    /// <summary>MORPH is on no button until the player gives it one, and a press then rolls her up, and out again.</summary>
    [Check]
    public void MorphIsOnNoButtonUntilThePlayerGivesItOne()
    {
        using GlitchPlay play = Play();
        Expect.Equal("", string.Join(' ', play.Session.Schemes.Mapping.ButtonsOf(play.Session.Schemes.Play, "morph")), "MORPH is on no button");
        Hold(play, 1, "morph");
        Hold(play, 20);
        Expect.True(play.Samus.State is CrawlingState, $"a press rolls her up, and not into {play.Samus.State.GetType().Name}");
        Hold(play, 1, "morph");
        Hold(play, 20);
        Expect.True(play.Samus.State is CrouchingState, $"and another rolls her out, and not into {play.Samus.State.GetType().Name}");
    }
}
