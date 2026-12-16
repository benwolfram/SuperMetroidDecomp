using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Spazer + Plasma (SpazerPlasmaMix) as an option of the project's mod <c>redux</c>, SPAZER +
/// PLASMA: the equipment page lets the Spazer and the Plasma Beam be on together ($82:AFD6), and the two together fire
/// three Plasma beams in the Spazer's colours, of 350 and charged 1050 ($93:83A1, $93:83C1), that enemies take as they
/// take the Plasma Beam; all of it the pause screen's, her beam's and the pictures' data.
/// </summary>
public sealed class ReduxSpazerPlasmaChecks
{
    /// <summary>The project's mod of Super Metroid Redux, its Spazer + Plasma on, its other options off.</summary>
    private static readonly ProjectMod Mixed = new("redux", "spazer_plasma");

    /// <summary>The project's mod of Super Metroid Redux, with its Spazer + Plasma off.</summary>
    private static readonly ProjectMod Without = new("redux");

    /// <summary>
    /// With every beam had and the Spazer alone on, the selector on the boots: left, then confirm on the next update,
    /// switch the Plasma Beam on by the beams' own rules. With the option on the Spazer stays on with it (the beam
    /// words $C); off, the cartridge's rule turns the Spazer off ($8), as <see cref="EquipmentPageChecks"/> has it.
    /// </summary>
    [Check]
    public void TheEquipmentPageLetsTheSpazerAndThePlasmaBeamBeOnTogether()
    {
        Expect.Equal("000C", BeamsSwitched(Mixed), "with the option on");
        Expect.Equal("0008", BeamsSwitched(Without), "with the option off");
    }

    /// <summary>
    /// With the Spazer and the Plasma Beam on, standing facing right, a shot fired is the option's: Redux's 350 for the
    /// two together, the hit kinds the Plasma Beam's alone, so every enemy takes it as it takes the Plasma Beam, and
    /// the pictures the option draws from the Plasma Beam's characters, each shown. With Wave and Ice on too it is the
    /// 500 of the four together. Off, the shot is the cartridge's VAR Beam (#4624).
    /// </summary>
    [Check]
    public void TheTwoTogetherFireThreePlasmaBeams()
    {
        string plasma;
        using (GlitchPlay alone = ReduxPhysicsChecks.Play("redux_spazer_plasma_alone", Mixed))
        {
            alone.Samus.Inventory.Grant(Equipment.PlasmaBeam);
            plasma = Kinds(Fired(alone));
        }

        using (GlitchPlay on = ReduxPhysicsChecks.Play("redux_spazer_plasma", Mixed))
        {
            Samus samus = on.Samus;
            samus.Inventory.Grant(Equipment.Spazer);
            samus.Inventory.Grant(Equipment.PlasmaBeam);
            Expect.True(samus.Inventory.IsOn(Equipment.Spazer), "the Spazer on");
            Expect.True(samus.Inventory.IsOn(Equipment.PlasmaBeam), "the Plasma Beam on with it");
            Projectile shot = Fired(on);
            Expect.Equal(350, shot.Hit.Damage, "the two together's hit");
            Expect.Equal(plasma, Kinds(shot), "the Plasma Beam's kinds");
            Expect.Equal("samus/shots/spazer_plasma/plain_{direction}.json", shot.Settings.Timeline, "its timeline");
            Expect.True(shot.ShowsPicturesIn("samus/shots/combined/spazer"), "the shot shows the option's pictures");
            Image first = on.Session.Content.ReadPicture("samus/shots/combined/spazer/a23f.png");
            Expect.Equal(new Vector2I(8, 8), first.GetSize(), "the first picture's size");
            Expect.True(Enumerable.Range(0, 64).Any(at => first.GetPixel(at % 8, at / 8).A > 0), "it shows");

            // Her shots leave the room before the next.
            for (int update = 0; update < 100; update++)
                on.Step();
            samus.Inventory.Grant(Equipment.WaveBeam);
            samus.Inventory.Grant(Equipment.IceBeam);
            Projectile all = Fired(on);
            Expect.Equal(500, all.Hit.Damage, "the four together's hit");
            const string four = "samus/shots/spazer_plasma_ice_wave/plain_{direction}.json";
            Expect.Equal(four, all.Settings.Timeline, "the four's timeline");
        }

        using GlitchPlay off = ReduxPhysicsChecks.Play("redux_spazer_plasma_off", Without);
        off.Samus.Inventory.Grant(Equipment.Spazer);
        off.Samus.Inventory.Grant(Equipment.PlasmaBeam);
        Expect.True(Fired(off).Hit.CarriesAny([new HitKind("var_beam")]), "off, the shot is the VAR Beam's");
    }

    /// <summary>
    /// The Plasma Beam picked up from where it lies, the Spazer had and on: with the option on the Spazer stays on with
    /// it, as Redux's $84:88C5 BRA skips the pickups' switching off; off, the pickup switches the Spazer off.
    /// </summary>
    [Check]
    public void PickingUpThePlasmaBeamLeavesTheSpazerOn()
    {
        Expect.True(SpazerOnAfterPickingUpPlasma(Mixed), "with the option on");
        Expect.False(SpazerOnAfterPickingUpPlasma(Without), "with the option off");
    }

    /// <summary>
    /// With both on, her beams show the Spazer's colours, the two with the Wave Beam the Spazer and Wave Beam's and so
    /// on, as Redux's palettes for them ($90:FF20 entries 12 to 15) are the Spazer's (4 to 7); and her charge flare is
    /// drawn from the Plasma Beam's characters, which Redux uploads for them ($90:FF40 entries 12 to 15, $F800). The
    /// Power Beam's fifth colour is $10A0 for the cartridge's $10AD, as Redux's word at $90:C3E8 leaves it.
    /// </summary>
    [Check]
    public void TheTwoTogetherShowTheSpazersColoursAndThePlasmaBeamsFlare()
    {
        using (GlitchPlay on = ReduxPhysicsChecks.Play("redux_spazer_plasma_colours", Mixed))
        {
            Samus samus = on.Samus;
            samus.Inventory.Grant(Equipment.Spazer);
            samus.Inventory.Grant(Equipment.PlasmaBeam);
            Expect.Equal("beam_spazer_0", samus.Colours.BeamsOf(samus.BeamsSwitchedOn), "the two together");
            Expect.True(FlareShows(on, "samus/shots/plasma/pictures"), "the flare is the Plasma Beam's");
            Expect.Equal("002921", PowerBeamColourFour(on), "the Power Beam's fifth colour");
            samus.Inventory.Grant(Equipment.WaveBeam);
            samus.Inventory.Grant(Equipment.IceBeam);
            Expect.Equal("beam_spazer_ice_wave_0", samus.Colours.BeamsOf(samus.BeamsSwitchedOn), "with Wave and Ice");
        }

        using GlitchPlay off = ReduxPhysicsChecks.Play("redux_spazer_plasma_colours_off", Without);
        off.Samus.Inventory.Grant(Equipment.Spazer);
        off.Samus.Inventory.Grant(Equipment.PlasmaBeam);
        Expect.Equal("beam_plasma_0", off.Samus.Colours.BeamsOf(off.Samus.BeamsSwitchedOn), "off, the VAR Beam's");
        Expect.False(FlareShows(off, "samus/shots/plasma/pictures"), "off, the flare is the VAR Beam's");
        Expect.Equal("6b2921", PowerBeamColourFour(off), "off, the Power Beam's fifth colour");
    }

    /// <summary>
    /// With Weapon Tuning on too, every beam flies at the cartridge's speed, as Redux's speeds with the option on
    /// ($90:B1B3, $90:FEC0: $0400 straight and $02AB diagonally for every beam) give it in place of Weapon Tuning's:
    /// the option is higher in the list. With Weapon Tuning alone the Plasma Beam flies faster.
    /// </summary>
    [Check]
    public void EveryBeamFliesAtTheCartridgesSpeedWithTheOption()
    {
        const string cartridge = "4.0625/2.73046875";
        var both = new ProjectMod("redux", "spazer_plasma", "weapon_tuning");
        using (GlitchPlay on = ReduxPhysicsChecks.Play("redux_spazer_plasma_speed", both))
        {
            Inventory inventory = on.Samus.Inventory;
            WeaponStats beam = on.Samus.Weapons.Named(Arsenal.Beam);
            Expect.Equal(cartridge, Speeds(beam, inventory), "the power beam");
            inventory.Grant(Equipment.PlasmaBeam);
            Expect.Equal(cartridge, Speeds(beam, inventory), "the Plasma Beam");
            inventory.Grant(Equipment.WaveBeam);
            Expect.Equal(cartridge, Speeds(beam, inventory), "the Plasma and Wave Beams");
            inventory.Grant(Equipment.Spazer);
            Expect.Equal(cartridge, Speeds(beam, inventory), "the two together with the Wave Beam");
        }

        var tuning = new ProjectMod("redux", "weapon_tuning");
        using GlitchPlay tuned = ReduxPhysicsChecks.Play("redux_spazer_plasma_tuned", tuning);
        Samus alone = tuned.Samus;
        alone.Inventory.Grant(Equipment.PlasmaBeam);
        Expect.Equal("6.0625/4.73046875", Speeds(alone.Weapons.Named(Arsenal.Beam), alone.Inventory), "tuning alone");
    }

    /// <summary>The colour her body's fifth beam colour shows with the Power Beam, as the laid colours give.</summary>
    private static string PowerBeamColourFour(GlitchPlay play)
    {
        string laid = "";
        play.Session.Content.ReadData("samus/colours.json", text => laid = text);
        using var colours = System.Text.Json.JsonDocument.Parse(laid);
        return colours.RootElement.GetProperty("shades").GetProperty("beam_power_0").GetProperty("samus/body")
            .GetProperty("848484/4").GetString() ?? "";
    }

    /// <summary>How fast her beam flies straight and diagonally with what she has on.</summary>
    private static string Speeds(WeaponStats beam, Inventory inventory) =>
        $"{beam.SpeedFor(inventory, diagonal: false).ToNumber()}/{beam.SpeedFor(inventory, diagonal: true).ToNumber()}";

    /// <summary>
    /// Whether her charge flare's glow, the Charge Beam given her and her beam held until it is charged, shows pictures
    /// from <paramref name="folder"/>.
    /// </summary>
    private static bool FlareShows(GlitchPlay play, string folder)
    {
        play.Samus.Inventory.Grant(Equipment.ChargeBeam);
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 90; update++)
            play.Step(GameAction.Attack);
        SamusFlare flare = Descendants(play.Samus).OfType<SamusFlare>().Single();
        return flare.GetNode<ActorVisual>("Glow").ShowsPicturesIn(folder);
    }

    /// <summary>Every node under <paramref name="node"/>.</summary>
    private static IEnumerable<Node> Descendants(Node node) =>
        node.GetChildren().SelectMany(child => (IEnumerable<Node>)[child, .. Descendants(child)]);

    /// <summary>
    /// Whether the Spazer is on after she, with it had and on, walks to the Plasma Beam laid where the Morph Ball lies
    /// and picks it up, with <paramref name="mod"/> laid, the message it brings handed back.
    /// </summary>
    private static bool SpazerOnAfterPickingUpPlasma(ProjectMod mod)
    {
        using var play = new GlitchPlay(
            "res://game/rooms/brinstar/morph_ball.tscn", PixelPosition.FromWhole(1360, 640), Facing.Right,
            projectMods: [mod], tasSync: false);
        GameSession session = play.Session;
        WorldIndex index = session.WorldIndex;
        var items = new Dictionary<string, string>(index.Authored.Items)
        {
            ["morph_ball_exposed_morph_ball"] = "items/plasma_beam.json",
        };
        session.UseLayout(
            index.Laid(index.Authored.Leads, items, index.Authored.Places, new Dictionary<string, Vector2I>()));
        play.Restart(PixelPosition.FromWhole(1080, play.RestingY(1080, 40)), Facing.Right);
        play.Samus.Inventory.Grant(Equipment.Spazer);
        Expect.True(play.Samus.Inventory.IsOn(Equipment.Spazer), "the Spazer on before");
        for (int update = 0; !play.Samus.Inventory.Owns(Equipment.PlasmaBeam); update++)
        {
            if (update > 200)
                throw new CheckFailedException("She did not pick up the Plasma Beam in 200 updates.");
            play.Step(GameAction.Right);
        }

        for (int update = 0; session.Mode is not PlayingMode; update++)
        {
            if (update > 1000)
                throw new CheckFailedException("The message did not hand back in 1000 updates.");
            play.Step(update % 2 == 0 ? [GameAction.Jump] : []);
        }

        Expect.True(play.Samus.Inventory.IsOn(Equipment.PlasmaBeam), "the Plasma Beam on");
        return play.Samus.Inventory.IsOn(Equipment.Spazer);
    }

    /// <summary>The kinds of <paramref name="shot"/>'s hit, by name.</summary>
    private static string Kinds(Projectile shot) =>
        string.Join(",", shot.Hit.Kinds.Select(kind => kind.Name).Order(StringComparer.Ordinal));

    /// <summary>The newest shot of hers that leaves as she presses attack, standing.</summary>
    private static Projectile Fired(GlitchPlay play)
    {
        Samus samus = play.Samus;
        var before = play.Room.Projectiles.Where(shot => shot.Launcher == samus).ToHashSet();
        for (int update = 0; update < 20; update++)
            play.Step();
        play.Step(GameAction.Attack);
        play.Step();
        return play.Room.Projectiles.FirstOrDefault(shot => shot.Launcher == samus && !before.Contains(shot))
            ?? throw new CheckFailedException("She fired no shot.");
    }

    /// <summary>
    /// The beams on, as a hexadecimal beam word, after the equipment page is driven as <see
    /// cref="EquipmentPageChecks.SpazerAndPlasmaSelectionMatchesTheCartridge"/> drives it, with <paramref name="mod"/>
    /// laid: right into the suits, down into the boots, left onto the Plasma Beam, then confirm.
    /// </summary>
    private static string BeamsSwitched(ProjectMod mod)
    {
        string[] beams =
            [Equipment.ChargeBeam, Equipment.IceBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam];
        string[] items = [Equipment.Bombs, Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.SpeedBooster];
        using GlitchPlay play = ReduxPhysicsChecks.Play("redux_spazer_plasma_page", mod);
        Samus samus = play.Samus;
        foreach (string equipment in (string[])[.. beams, .. items])
        {
            samus.Inventory.Grant(equipment);
            samus.Inventory.Switch(equipment, equipment == Equipment.Spazer || items.Contains(equipment));
        }

        var presses = new Dictionary<int, GameAction[]>
        {
            [200] = [GameAction.MenuRight],
            [202] = [GameAction.MenuDown],
            [210] = [GameAction.MenuLeft],
            [211] = [GameAction.Jump, GameAction.Confirm],
        };
        play.Step(GameAction.Pause);
        for (int update = 0, inUse = 0; inUse <= 240; update++)
        {
            if (update == 2000)
                throw new CheckFailedException("The pause screen did not come into use.");
            if (play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse })
            {
                play.Step();
                continue;
            }

            inUse++;
            GameAction[] now = inUse <= 40 ? [Actions.AngleUp] : presses.GetValueOrDefault(inUse, []);
            play.Step(now);
        }

        (string Equipment, int Bit)[] bits =
        [
            (Equipment.WaveBeam, 1), (Equipment.IceBeam, 2), (Equipment.Spazer, 4), (Equipment.PlasmaBeam, 8),
            (Equipment.ChargeBeam, 0x1000),
        ];
        return bits.Where(bit => samus.Inventory.IsOn(bit.Equipment)).Sum(bit => bit.Bit).ToString("X4");
    }
}
