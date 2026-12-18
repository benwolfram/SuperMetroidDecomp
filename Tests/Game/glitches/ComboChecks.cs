using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using Godot;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// When a charged beam lets loose its special attack as the cartridge's does, glitches included: Classic's technique
/// verifications, each against the original CPU's records its capture keeps.
/// </summary>
public sealed partial class ComboChecks
{
    /// <summary>The ability the beam <paramref name="beam"/> grants, by which its special attack is known.</summary>
    private static string AbilityOf(string beam) => beam switch
    {
        Equipment.WaveBeam => Abilities.WaveShots,
        Equipment.IceBeam => Abilities.IceShots,
        Equipment.Spazer => Abilities.SpazerShots,
        Equipment.PlasmaBeam => Abilities.PlasmaShots,
        _ => throw new CheckFailedException($"{beam} has no special attack."),
    };

    /// <summary>
    /// Every one of the twelve combinations of the Wave, Ice, Spazer and Plasma beams with the Charge Beam, none, one or
    /// two Power Bombs selected, and the beam charged to one update short of full; then the attack held, held in a spin
    /// jump or a turn for 20 updates, let go and pressed again, or, after the attack, the ball's bombs laid every other
    /// update: her charge and her Power Bombs match the original CPU's on every update of 160, and her bombs out. Just
    /// one of the four beams lets its attack loose, spending a Power Bomb or, with none, for nothing, as the charge comes
    /// full and is held; a spin or a turn holds the charge back (https://wiki.supermetroid.run/Charge_Beam_Combos):
    /// Classic's Charge Beam combo admission (#416, its native capture <c>combo-input-416.zip</c>, all 148 cases). The
    /// Power Bombs are chosen with none as a Crystal Flash from exactly ten leaves them. The probe's room had no floor and
    /// prescribed her pose; the check's has one at her feet, plays her spin or turn from it, held where she stood as the
    /// probe's pose was, and stands her again at update 20 as the probe's script did; the probe's ball never moved, so
    /// the check holds it where it was through its bombs' blasts; the view stands at the room's top, where the probe's
    /// stood.
    /// </summary>
    [Check]
    public void ComboAdmissionsMatchTheCartridge()
    {
        string[] lines = Lines("combo-input-416.zip", "combo-input-416-v3.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int chargeColumn, int pbColumn, int countColumn, int bombsColumn) =
            (Column("frame"), Column("charge"), Column("pb"), Column("count"), Column("bombs"));
        // She stands where the probe stood her, at 128, on a floor at her feet, and the view rests where the probe's
        // stood, at the room's top: an attack's lights turn and fall by the view's top as they did on the cartridge.
        PixelPosition stood = PixelPosition.FromWhole(128, 128);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = StandingFloor(stood);
        // The probe's room was two screens tall and its view never moved from the top: the lower screen is closed to
        // the check's view, which rests on the top one.
        var room = new GlitchRoom("combo_input", [.. Enumerable.Range(0, 32).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
            Screens = [(int)ScreenScroll.OpenAlignedToTop, (int)ScreenScroll.Closed],
        };
        (string Equipment, int Bit)[] beams = [(Equipment.WaveBeam, 1), (Equipment.IceBeam, 2), (Equipment.Spazer, 4), (Equipment.PlasmaBeam, 8)];
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Beam: int.Parse(cells[0]), Ammo: int.Parse(cells[1]), Script: int.Parse(cells[2]))))
        {
            (int beam, int ammo, int script) = group.Key;
            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(Equipment.MorphBall);
            samus.Inventory.Grant(Equipment.Bombs);
            foreach ((string equipment, int bit) in beams)
            {
                if ((beam & bit) != 0)
                    samus.Inventory.Grant(equipment);
            }

            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            string label = $"case {beam},{ammo},{script}";

            // Power Bombs chosen, then the beam charged to one update short of full.
            play.Step(Actions.ItemSelect);
            play.Step();
            Expect.Equal(Amounts.PowerBombs, samus.Selected, $"{label}: the item chosen");
            samus.Inventory.Restore(Amounts.PowerBombs, ammo);
            for (int update = 0; samus.Weapons.ChargedFor < 119; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"{label}: the beam did not charge.");
                play.Step(GameAction.Attack);
            }

            Expect.Equal(119, samus.Weapons.ChargedFor, $"{label}: the charge before the first update");
            PixelPosition? ballAt = null;
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                if (script == 1 && frame == 0)
                {
                    samus.ChangeState(new SpinJumpingState(SpinJumpingState.Start.FromGround));
                    play.HoldAlready(GameAction.Attack, GameAction.Jump);
                }
                // The probe set the spin's pose and moved her not at all, nor its view: she is held where she stood.
                if (script == 1 && frame < 20)
                {
                    samus.Position = stood;
                    samus.Velocity = PixelVelocity.Zero;
                }

                // The probe held the turn's pose for 20 updates: the turn is begun again on each, where she stood.
                if (script == 2 && frame < 20)
                {
                    samus.ChangeState(new TurningState());
                    samus.Facing = Facing.Right;
                    samus.Position = stood;
                    samus.Velocity = PixelVelocity.Zero;
                }

                if (script is 1 or 2 && frame == 20)
                {
                    samus.ChangeState(new StandingState());
                    samus.Position = stood;
                    samus.Velocity = PixelVelocity.Zero;
                }

                if (script == 4 && frame == 2)
                {
                    // The probe pressed shoot afresh on update 2 though it had held it through update 1, as no
                    // controller can: nothing counts as held as the update begins.
                    samus.ChangeState(new CrawlingState());
                    play.HoldAlready();
                    ballAt = stood;
                }

                // The probe ran none of her movement, so its ball lay still where she had stood through its bombs'
                // blasts: the check holds the ball there, as the ball, on each update after.
                if (script == 4 && frame > 2 && ballAt is { } still)
                {
                    if (samus.State is not CrawlingState)
                        samus.ChangeState(new CrawlingState());
                    samus.Position = still;
                    samus.Velocity = PixelVelocity.Zero;
                }
                var held = new List<GameAction>();
                bool attack = script switch
                {
                    3 => frame >= 1,
                    4 => frame < 2 || frame % 2 == 0,
                    _ => true,
                };
                if (attack)
                    held.Add(GameAction.Attack);
                if (script == 4 && frame == 2)
                    held.Add(Actions.ItemCancel);

                // The jump held keeps her in the spin through its 20 updates, as the probe's pose was held.
                if (script == 1 && frame < 20)
                    held.Add(GameAction.Jump);
                play.Step([.. held]);

                // The cartridge's count of the charge stops once it is full; the game's counts every update held.
                int charge = Math.Min(samus.Weapons.ChargedFor, samus.Values.SpecialAttackUpdates);
                // The places her shots and her bombs hold, as the cartridge counts its projectiles and its bombs: an
                // attack's lights and a beam's shot; a bomb, and its blast while it lasts in the bomb's place.
                int shots = samus.Weapons.PlacesHeld(samus.Weapons.Named(Arsenal.Beam).Pool);
                int bombs = samus.Weapons.PlacesHeld(samus.Weapons.Named(Arsenal.Bomb).Pool);
                string actual = $"{Hex(charge)},{Hex(samus.Inventory.Amount(Amounts.PowerBombs))},{Hex(shots)},{Hex(bombs)}";
                string expected = $"{fields[chargeColumn]},{fields[pbColumn]},{fields[countColumn]},{fields[bombsColumn]}";
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: charge,pb,shots,bombs expected {expected}, got {actual}, in {samus.State.GetType().Name} " +
                        $"at {samus.Position.X.Whole},{samus.Position.Y.Whole}, the view at {play.Session.Camera.Left},{play.Session.Camera.Top}.");
                }
            }

            played++;
        }

        Expect.Equal(12 * 3 * 4 + 4, played, "the cases played");
    }

    /// <summary>
    /// The special attack's dispatch in every one of Classic's 432 cases of it (#416, its activation slice, made again as
    /// whole updates on the original CPU, <c>combo-activation-416.zip</c>): Samus standing with the Charge Beam and one of
    /// twelve sets of the Wave (1), Ice (2), Spazer (4) and Plasma (8) beams, 0, 1 or 2 Power Bombs, the Power Bombs
    /// chosen or not, facing either way, and nothing out, or an Ice or a Plasma attack's four lights out. With nothing
    /// out she holds the attack from update 0, the Power Bombs chosen with item cancel held, so the dispatch is asked as
    /// the charge comes full on update 120; chosen with none, as a Crystal Flash from exactly ten leaves them. With lights
    /// out, which play never brings about (they set the charge to nought on every update they live), the case is
    /// hand-authored: she charges with nothing chosen and the Ice or Plasma Beam alone, and as update 125 begins that
    /// attack's own lights are put out, then the case's beams, Power Bombs and choice set. Her place, her Power Bombs,
    /// the choice, the charge as the cartridge counts it, her shots out and every shot's place match from update 110 to
    /// 40 after the asking. As the technique's page has it (https://wiki.supermetroid.run/Charge_Beam_Combos), only one
    /// of the four beams lets its attack loose, for a Power Bomb; with none it is had for nothing, and the choice goes
    /// back to the beam as the last is spent. The Power Bomb is spent before the attack is tried, so an Ice or a Plasma
    /// attack pressed while its own lights are out spends one and starts nothing; a Wave or Spazer attack takes the
    /// places over.
    /// </summary>
    [Check]
    public void ComboActivationsMatchTheCartridge()
    {
        string[] lines = Lines("combo-activation-416.zip", "combo-activation-416.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn, int pbColumn, int hudColumn, int chargeColumn, int countColumn, int lightsColumn) =
            (Column("frame"), Column("x"), Column("y"), Column("pb"), Column("hud"), Column("charge"), Column("count"), Column("lights"));
        const int FirstCompared = 110;
        PixelPosition stood = PixelPosition.FromWhole(128, 123);
        GlitchRoom room = GlitchRoom.Open("combo_activation", 16, 14, (_, row) => row == 9) with { Screens = [(int)ScreenScroll.OpenAlignedToTop] };
        (string Equipment, int Bit)[] beams = [(Equipment.WaveBeam, 1), (Equipment.IceBeam, 2), (Equipment.Spazer, 4), (Equipment.PlasmaBeam, 8)];
        static string Places(IEnumerable<string> places) => string.Join(";", places.Order(StringComparer.Ordinal));
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => string.Join(",", cells[..5])))
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (int beam, int ammo, bool selected, bool left, int existing) = (key[0], key[1], key[2] == 1, key[3] == 1, key[4]);
            string label = $"case {group.Key}";
            using var play = new GlitchPlay(room, stood, left ? Facing.Left : Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            void Equip(int bits)
            {
                foreach ((string equipment, int bit) in beams)
                {
                    if ((bits & bit) != 0)
                        samus.Inventory.Grant(equipment);
                    if (samus.Inventory.Owns(equipment))
                        samus.Inventory.Switch(equipment, (bits & bit) != 0);
                }
            }

            int asked = existing == 0 ? 120 : 125;
            if (existing == 0)
            {
                Equip(beam);
                samus.Inventory.Fill(Amounts.PowerBombs);
                if (selected)
                {
                    // Chosen with item cancel held, as the cartridge then puts the item away once it is used.
                    play.Step(Actions.ItemCancel);
                    play.Step(Actions.ItemCancel, Actions.ItemSelect);
                    Expect.Equal(Amounts.PowerBombs, samus.Selected, $"{label}: the item chosen");
                }

                samus.Inventory.Restore(Amounts.PowerBombs, ammo);
            }
            else
            {
                Equip(existing == 1 ? 2 : 8);
            }

            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                if (existing != 0 && frame == asked)
                {
                    // Hand-authored: the attack's lights put out with the charge full, then the case set.
                    Expect.True(samus.Weapons.ChargedFor >= samus.Values.SpecialAttackUpdates, $"{label}: the charge full before the lights");
                    Expect.True(samus.PutOutSpecialAttack(existing == 1 ? Abilities.IceShots : Abilities.PlasmaShots), $"{label}: the lights put out");
                    Equip(beam);
                    samus.Inventory.Fill(Amounts.PowerBombs);
                    if (selected)
                        samus.Select(Amounts.PowerBombs);
                    else
                        samus.SelectBeam();
                    samus.Inventory.Restore(Amounts.PowerBombs, ammo);
                }

                play.Step(GameAction.Attack);
                if (frame < FirstCompared)
                    continue;

                // Her shots out besides her bombs, as the cartridge counts its projectiles, and their places.
                Projectile[] shots = [.. play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile))];
                string actual = string.Join(",", Hex(samus.Position.X.Whole), Hex(samus.Position.Y.Whole), Hex(samus.Inventory.Amount(Amounts.PowerBombs)),
                    Hex(samus.Selected == Amounts.PowerBombs ? 3 : samus.Selected.Length == 0 ? 0 : -1),
                    Hex(Math.Min(samus.Weapons.ChargedFor, samus.Values.SpecialAttackUpdates)), Hex(shots.Length),
                    Places(shots.Select(shot => $"{Hex(shot.Position.X.Whole)}:{Hex(shot.Position.Y.Whole)}")));
                string expected = string.Join(",", fields[xColumn][..4], fields[yColumn][..4], fields[pbColumn], fields[hudColumn], fields[chargeColumn], fields[countColumn],
                    Places(fields[lightsColumn].Split(';', StringSplitOptions.RemoveEmptyEntries).Select(slot => string.Join(":", slot.Split(':')[2..]))));
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: x,y,pb,hud,charge,count,places expected {expected}, got {actual}, in {samus.State.GetType().Name}.");
                }
            }

            played++;
        }

        Expect.Equal(432, played, "the cases played");
    }

    /// <summary>
    /// The ball's bombs and Power Bombs asked for in Classic's bomb admission cases (#416, its slice made again as whole
    /// updates on the original CPU, <c>bomb-admission-416.zip</c>): the ball at rest, a Power Bomb laid on update 2 and
    /// its blast running or not, and 0, 1, 4 or 5 places held (the Power Bomb's among them where it is out, the rest by
    /// bombs laid two updates apart up to update 78, her wait set to nought before each press); then as update 80 begins
    /// the Power Bombs chosen or not with 0 or 1 of them, bombs switched on or off, and her wait set to one more than the
    /// case's cooldown, 0, 1, 2 or 40; and on 80 the attack pressed afresh or held from before. Her place, her Power Bombs,
    /// the choice, the places her bombs hold and where her bombs are match on every update of 101. The first bomb goes
    /// whatever the wait; another needs fewer than five out and the wait at nought; a Power Bomb waits for the last one's
    /// blast. Classic's slice also set the cartridge's flag of a Power Bomb out with no Power Bomb among the places held,
    /// which the cartridge never does (the flag is cleared at the blast's end and the Power Bomb frees its place on its
    /// next step), and took 256 for the last cooldown, which no writer of the wait ever sets (every one sets 0 to 40):
    /// the first are not played and the second is played with 40, the longest wait the cartridge sets. 448 cases.
    /// </summary>
    [Check]
    public void BombAdmissionsMatchTheCartridge()
    {
        string[] lines = Lines("bomb-admission-416.zip", "bomb-admission-416.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn, int pbColumn, int hudColumn, int countColumn, int bombsAtColumn) =
            (Column("frame"), Column("x"), Column("y"), Column("pb"), Column("hud"), Column("bomb_count"), Column("bombsAt"));
        const int Asked = 80;
        PixelPosition rest = PixelPosition.FromWhole(128, 137);
        GlitchRoom room = GlitchRoom.Open("bomb_admission", 16, 14, (_, row) => row == 9) with { Screens = [(int)ScreenScroll.OpenAlignedToTop] };
        static string Places(IEnumerable<string> places) => string.Join(";", places.Order(StringComparer.Ordinal));
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => string.Join(",", cells[..7])))
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (bool selected, int count, int cooldown, int ammo, bool edge, bool bombs, bool armed) =
                (key[0] == 1, key[1], key[2], key[3], key[4] == 1, key[5] == 1, key[6] == 1);
            string label = $"case {group.Key}";
            int laid = armed ? count - 1 : count, firstBomb = Asked - 2 * laid;
            int lastPress = laid > 0 ? Asked - 2 : armed ? 2 : -1;
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 123), Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.MorphBall);
            samus.Inventory.Grant(Equipment.Bombs);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Restore(Amounts.PowerBombs, armed ? ammo + 1 : ammo);
            // The ball rests on the floor from the start, where the probe set it.
            samus.ChangeState(new CrawlingState());
            samus.Position = rest;
            if (armed)
                samus.Select(Amounts.PowerBombs);

            // Held with nothing pressed: held from before she curled.
            if (!edge && lastPress < 0)
                play.HoldAlready(GameAction.Attack);
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                bool bombPress = laid > 0 && frame >= firstBomb && frame < Asked && (frame - firstBomb) % 2 == 0;
                if (armed && frame == 64)
                    samus.SelectBeam();
                if (bombPress)
                    samus.Weapons.SetWait(0);
                if (frame == Asked)
                {
                    samus.Inventory.Fill(Amounts.PowerBombs);
                    if (selected)
                        samus.Select(Amounts.PowerBombs);
                    else
                        samus.SelectBeam();
                    samus.Inventory.Restore(Amounts.PowerBombs, ammo);
                    samus.Inventory.Switch(Equipment.Bombs, bombs);
                    samus.Weapons.SetWait(cooldown + 1);
                }

                bool attack = armed && frame == 2 || bombPress || !edge && frame > lastPress || frame >= Asked;
                play.Step(attack ? [GameAction.Attack] : []);

                string hud = samus.Selected == Amounts.PowerBombs ? Hex(3) : samus.Selected.Length == 0 ? Hex(0) : "?";
                string actual = string.Join(",", Hex(samus.Position.X.Whole), Hex(samus.Position.Y.Whole), Hex(samus.Inventory.Amount(Amounts.PowerBombs)), hud,
                    Hex(samus.Weapons.PlacesHeld(samus.Weapons.Named(Arsenal.Bomb).Pool)),
                    Places(play.Room.Projectiles.Where(projectile => !play.Room.IsLeaving(projectile) &&
                        projectile.Hit.CarriesAny([new HitKind(HitKinds.Bomb), new HitKind(HitKinds.PowerBomb)]))
                        .Select(bomb => $"{Hex(bomb.Position.X.Whole)}:{Hex(bomb.Position.Y.Whole)}")));
                string expected = string.Join(",", fields[xColumn][..4], fields[yColumn][..4], fields[pbColumn], fields[hudColumn], fields[countColumn],
                    Places(fields[bombsAtColumn].Split(';', StringSplitOptions.RemoveEmptyEntries).Select(slot => string.Join(":", slot.Split(':')[1..]))));
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: x,y,pb,hud,bombs held,places expected {expected}, got {actual}, in {samus.State.GetType().Name}.");
                }
            }

            played++;
        }

        Expect.Equal(448, played, "the cases played");
    }

    /// <summary>
    /// The grapple beam under a Charge Beam combo's lights in every one of Classic's 32 cases of it (#416, its grapple
    /// admission slice, made again as whole updates on the original CPU, <c>combo-grapple-416.zip</c>): Samus with the
    /// Charge Beam, one of the four beams, the grapple and two Power Bombs chosen holds the attack from update 0, lets the
    /// attack loose on 120 and lets it go; on 130 she chooses the grapple with Select, and the attack is pressed on 130,
    /// on 129 (the Power Bombs still chosen, held on 130), on both (pressed afresh on 130, as a pause between them leaves
    /// it, the press of 129 kept), or not at all. As 130 begins her wait is set to one more than the case's cooldown, 0 or
    /// 2, which that update's step brings it to, where the lights' hold gives 1. Her place, her Power Bombs, the choice,
    /// her shots out and their places, whether the grapple is out, and its end and length while it is, match from update
    /// 110 to 160: a press on either update fires the grapple whatever the wait, no Power Bomb more is spent, and the four
    /// lights go on.
    /// </summary>
    [Check]
    public void GrappleFiredUnderACombosLightsMatchesTheCartridge()
    {
        string[] lines = Lines("combo-grapple-416.zip", "combo-grapple-416.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn, int pbColumn, int hudColumn, int countColumn, int grappleColumn, int endColumn, int lengthColumn, int lightsColumn) =
            (Column("frame"), Column("x"), Column("y"), Column("pb"), Column("hud"), Column("count"), Column("grapple"), Column("end"), Column("length"), Column("lights"));
        const int FirstCompared = 110, Chosen = 130;
        PixelPosition stood = PixelPosition.FromWhole(128, 123);
        GlitchRoom room = GlitchRoom.Open("combo_grapple", 16, 14, (_, row) => row == 9) with { Screens = [(int)ScreenScroll.OpenAlignedToTop] };
        var beams = new Dictionary<int, string> { [1] = Equipment.WaveBeam, [2] = Equipment.IceBeam, [4] = Equipment.Spazer, [8] = Equipment.PlasmaBeam };
        static string Places(IEnumerable<string> places) => string.Join(";", places.Order(StringComparer.Ordinal));
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => string.Join(",", cells[..4])))
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (string beam, int cooldown, bool edge, bool previous) = (beams[key[0]], key[1], key[2] == 1, key[3] == 1);
            string label = $"case {group.Key}";
            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(beam);
            samus.Inventory.Grant(Equipment.GrappleBeam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            play.Step(Actions.ItemSelect);
            play.Step();
            Expect.Equal(Amounts.PowerBombs, samus.Selected, $"{label}: the item chosen");
            SamusGrapple grapple = samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                var held = new List<GameAction>();
                if (frame <= 120 || frame == Chosen - 1 && previous || frame >= Chosen && (edge || previous))
                    held.Add(GameAction.Attack);
                if (frame == Chosen)
                {
                    held.Add(Actions.ItemSelect);
                    samus.Weapons.SetWait(cooldown + 1);
                    // After a pause the attack held on both updates is pressed afresh, the press before it kept.
                    if (edge && previous)
                        play.HoldAlready();
                }

                play.Step([.. held]);
                if (frame < FirstCompared)
                    continue;

                Projectile[] shots = [.. play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile))];
                bool recordedOut = fields[grappleColumn] == "1";
                string hud = samus.Selected == Amounts.PowerBombs ? Hex(3) : samus.Selected == Equipment.GrappleBeam ? Hex(4) : samus.Selected.Length == 0 ? Hex(0) : "?";
                string actual = string.Join(",", Hex(samus.Position.X.Whole), Hex(samus.Position.Y.Whole), Hex(samus.Inventory.Amount(Amounts.PowerBombs)), hud,
                    Hex(shots.Length), grapple.IsOut ? "1" : "0",
                    recordedOut ? $"{Hex(grapple.Anchor.X.Whole)}:{Hex(grapple.Anchor.Y.Whole)},{Hex(grapple.Length)}" : "-",
                    Places(shots.Select(shot => $"{Hex(shot.Position.X.Whole)}:{Hex(shot.Position.Y.Whole)}")));
                string expected = string.Join(",", fields[xColumn][..4], fields[yColumn][..4], fields[pbColumn], fields[hudColumn], fields[countColumn], fields[grappleColumn],
                    recordedOut ? $"{fields[endColumn]},{fields[lengthColumn]}" : "-",
                    Places(fields[lightsColumn].Split(';', StringSplitOptions.RemoveEmptyEntries).Select(slot => string.Join(":", slot.Split(':')[2..]))));
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: x,y,pb,hud,count,grapple,end,length,places expected {expected}, got {actual}, in {samus.State.GetType().Name}.");
                }
            }

            played++;
        }

        Expect.Equal(32, played, "the cases played");
    }

    /// <summary>
    /// Missiles and Super Missiles under a Charge Beam combo's lights in every one of Classic's 96 cases of it (#416, its
    /// missile admission slice, made again as whole updates on the original CPU, <c>missile-admission-416.zip</c>): Samus
    /// with the Charge and Wave beams lets the Wave attack loose from play on update 120, its four lights out; with three
    /// of them (the fourth place cleared as 126 begins) or with a fifth shot (an uncharged one fired on 123, her wait set
    /// to nought), as 126 begins the Missiles or Super Missiles are chosen with 0 or 1 of each and her wait set to one
    /// more than the case's cooldown, 0, 1, 2 or 40; and on 126 the attack is pressed or not. Classic's slice took 256 for
    /// the last, to test that the cartridge reads only the wait's low byte; no writer of the wait ever sets its high byte
    /// (every one sets 0 to 40, and a count run below nought is cleared), so in every state the cartridge reaches its byte
    /// is the whole wait, and the case is played with the longest wait it sets, 40. Her place, her Missiles,
    /// Super Missiles and Power Bombs, the choice, her shots out and their places match from update 110 to 156. A Missile
    /// goes with fewer than five shots out and a Super Missile with fewer than four, the wait at nought, the last of
    /// either putting it away.
    /// </summary>
    [Check]
    public void MissilesUnderACombosLightsMatchTheCartridge()
    {
        string[] lines = Lines("missile-admission-416.zip", "missile-admission-416.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn, int missilesColumn, int supersColumn, int pbColumn, int hudColumn, int countColumn, int shotsColumn) =
            (Column("frame"), Column("x"), Column("y"), Column("missiles"), Column("supers"), Column("pb"), Column("hud"), Column("count_out"), Column("shots"));
        const int FirstCompared = 110, Asked = 126, FifthShot = 123;
        PixelPosition stood = PixelPosition.FromWhole(128, 123);
        GlitchRoom room = GlitchRoom.Open("missile_admission", 16, 14, (_, row) => row == 9) with { Screens = [(int)ScreenScroll.OpenAlignedToTop] };
        // A Super Missile holds two of her shot places, as the cartridge's takes two slots: the places held are compared
        // with the cartridge's count. Its second slot is the cartridge's unseen link, which the game's Super Missile
        // keeps as a point it tries the terrain at, no body of its own: of the cartridge's Super Missile slots ($x2xx)
        // the one furthest along is the missile, each shot here flying right, and its place is compared.
        static string Places(IEnumerable<string> places) => string.Join(";", places.Distinct().Order(StringComparer.Ordinal));
        static IEnumerable<string> Recorded(string slots)
        {
            string[][] entries = [.. slots.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(slot => slot.Split(':'))];
            bool IsSuper(string[] entry) => (Convert.ToInt32(entry[1], 16) & 0x0F00) == 0x0200;
            string[][] supers = [.. entries.Where(IsSuper)];
            IEnumerable<string[]> kept = entries.Where(entry => !IsSuper(entry));
            if (supers.Length > 0)
                kept = kept.Append(supers.MaxBy(entry => Convert.ToInt32(entry[2], 16))!);
            return kept.Select(entry => $"{entry[2]}:{entry[3]}");
        }
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => string.Join(",", cells[..5])))
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (string chosen, int count, int cooldown, int ammo, bool edge) = (key[0] == 1 ? Amounts.Missiles : Amounts.SuperMissiles, key[1], key[2], key[3], key[4] == 1);
            string label = $"case {group.Key}";
            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(Equipment.WaveBeam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            samus.Inventory.SetCapacity(Amounts.Missiles, 1);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 1);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            samus.Select(Amounts.PowerBombs);
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                if (frame == FifthShot && count == 5)
                    samus.Weapons.SetWait(0);
                if (frame == Asked)
                {
                    if (count == 3)
                        samus.ClearShotPlace(3);
                    samus.Inventory.Fill(Amounts.Missiles);
                    samus.Inventory.Fill(Amounts.SuperMissiles);
                    samus.Select(chosen);
                    samus.Inventory.Restore(Amounts.Missiles, ammo);
                    samus.Inventory.Restore(Amounts.SuperMissiles, ammo);
                    samus.Weapons.SetWait(cooldown + 1);
                }

                bool attack = frame <= 120 || frame == FifthShot && count == 5 || frame >= Asked && edge;
                play.Step(attack ? [GameAction.Attack] : []);
                if (frame < FirstCompared)
                    continue;

                Projectile[] shots = [.. play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile))];
                string hud = samus.Selected.Length == 0 ? Hex(0) : samus.Selected == Amounts.Missiles ? Hex(1) : samus.Selected == Amounts.SuperMissiles ? Hex(2)
                    : samus.Selected == Amounts.PowerBombs ? Hex(3) : "?";
                string actual = string.Join(",", Hex(samus.Position.X.Whole), Hex(samus.Position.Y.Whole), Hex(samus.Inventory.Amount(Amounts.Missiles)),
                    Hex(samus.Inventory.Amount(Amounts.SuperMissiles)), Hex(samus.Inventory.Amount(Amounts.PowerBombs)), hud,
                    Hex(samus.Weapons.PlacesHeld(samus.Weapons.Named(Arsenal.Beam).Pool)),
                    Places(shots.Select(shot => $"{Hex(shot.Position.X.Whole)}:{Hex(shot.Position.Y.Whole)}")));
                string expected = string.Join(",", fields[xColumn][..4], fields[yColumn][..4], fields[missilesColumn], fields[supersColumn], fields[pbColumn], fields[hudColumn],
                    fields[countColumn], Places(Recorded(fields[shotsColumn])));
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: x,y,missiles,supers,pb,hud,count,places expected {expected}, got {actual}, in {samus.State.GetType().Name}.");
                }
            }

            played++;
        }

        Expect.Equal(96, played, "the cases played");
    }

    /// <summary>
    /// The Ice Beam's special attack let loose, and its first light meeting an enemy of 45, 90, 91 or 180 health that
    /// takes the light as most do, frozen instead of dying (the cartridge's vulnerability 2), as one that cannot be
    /// frozen ($82), or as one the light does not hurt and freezes all the same ($FF); the Ice Beam kept on or switched
    /// off after the attack; in Crateria or Norfair; the enemy frozen for 20 updates before the hit or not: whether it
    /// lives, its health, its freeze, its flash and how long it cannot be hit match the original CPU's on the update of
    /// the hit and the 29 after; and through the whole freeze, 420 updates, of one of 90 health taking the light as most
    /// do or not hurt by it, the Ice Beam kept on or switched off on update 0, 6 or 20, which thaws it on its next turn;
    /// and one of 180 health frozen with 0, 1, 2 or 400 updates of its freeze left, struck by the light without dying or
    /// not, the Ice Beam on or off: Classic's Ice Shield contact, thaw and frozen AI (#417, their probes made again on
    /// the original CPU as one, the light meeting the enemy within the cartridge's own enemy update as in play, each
    /// state of the frozen AI's given its real cause, <c>ice-hit-417.zip</c>, 96, 8 and 16 cases). The probe's enemy was one of its own,
    /// its definition and its vulnerabilities written into the ROM image and its own AI doing nothing; the check's is a
    /// Zoomer whose data the check authors to the probe's health and vulnerability, held off its own movement as the
    /// probe's did nothing, put where the light will meet it and taken out of the lights' way after the hit, as the
    /// probe moved the lights off. Norfair's freezes are the room's, as Norfair's rooms give them.
    /// </summary>
    [Check]
    public void IceShieldHitsMatchTheCartridge()
    {
        string[] lines = Lines("ice-hit-417.zip", "ice-hit-417.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        int[] keys = [Column("health"), Column("vuln"), Column("ice"), Column("area"), Column("frozen"), Column("struck"), Column("remove")];
        (int frameColumn, int aliveColumn, int healthColumn, int freezeColumn, int aiColumn, int flashColumn, int invColumn) =
            (Column("frame"), Column("alive"), Column("next_health"), Column("freeze"), Column("ai"), Column("flash"), Column("inv"));

        PixelPosition stood = PixelPosition.FromWhole(128, 128), aside = PixelPosition.FromWhole(16, 16);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = StandingFloor(stood);
        var room = new GlitchRoom("ice_hits", [.. Enumerable.Range(0, 14).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
            Screens = [(int)ScreenScroll.OpenAlignedToTop],
        };

        using var assets = new GlitchAssets();
        int cases = 0;
        // Each case is a run of the capture's rows from its update 0: a thaw case kept on to its end shares its settings
        // with a contact case, and is a run of its own after it.
        var runs = new List<List<string[]>>();
        foreach (string[] cells in lines.Skip(1).Select(line => line.Split(',')))
        {
            if (cells[frameColumn] == "0")
                runs.Add([]);
            runs[^1].Add(cells);
        }

        foreach (List<string[]> group in runs)
        {
            string settings = string.Join(",", keys.Select(key => group[0][key]));
            int[] key = [.. settings.Split(',').Select(int.Parse)];
            (int health, int vulnerability, bool ice, bool norfair, int frozenFor, bool struck, int removal) =
                (key[0], key[1], key[2] == 1, key[3] == 2, key[4], key[5] == 1, key[6]);
            string label = $"case {settings} of {group.Count} updates";

            // The enemy as the probe defined it: a Zoomer's data with the probe's health and its reaction to the light.
            System.Text.Json.Nodes.JsonNode data = GlitchAssets.ReadProjectData("enemies/zoomer.json");
            data["health"] = health;
            data["reactions"] = System.Text.Json.Nodes.JsonNode.Parse(vulnerability switch
            {
                2 => """{"ice": {"kinds": ["ice"], "damage": "full", "status": "frozen", "status_when": "instead_of_dying", "status_updates": 400, "status_unhittable_updates": 10}}""",
                0x82 => """{"ice": {"kinds": ["ice"], "damage": "full"}}""",
                0xFF => """{"ice": {"kinds": ["ice"], "damage": "none", "status": "frozen", "status_when": "always", "status_updates": 400, "status_unhittable_updates": 10}}""",
                _ => throw new CheckFailedException($"{label}: the probe has no vulnerability {vulnerability}."),
            });
            string definition = assets.WriteData($"ice_target_{health}_{vulnerability}", data);

            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(Equipment.IceBeam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            var target = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Enemy>();
            target.Set("DataFile", definition);
            target.Position = aside;
            Expect.True(play.Room.Spawn(target), $"{label}: the enemy placed");
            target.HoldOff(100_000);

            // The attack let loose as the charge comes full, and its lights let fly for eight updates.
            play.Step(Actions.ItemSelect);
            play.Step();
            for (int update = 0; samus.Weapons.ChargedFor < samus.Values.SpecialAttackUpdates; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"{label}: the beam did not charge.");
                play.Step(GameAction.Attack);
            }

            play.Step(GameAction.Attack);
            for (int update = 0; update < 8; update++)
                play.Step();

            // The case as the probe set it before the hit, and the enemy where the first light will meet it.
            if (!ice)
                samus.Inventory.Switch(Equipment.IceBeam, false);
            if (norfair)
                play.Room.StatusUpdates[Enemy.Frozen] = 300;
            if (frozenFor >= 0)
                target.BeginStatus(Enemy.Frozen, frozenFor);
            if (struck)
                target.Position = play.Room.Projectiles.First(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile)).Position;

            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                if (frame > 0 && GodotObject.IsInstanceValid(target) && play.Room.Enemies.Contains(target))
                    target.Position = aside;
                if (frame == removal)
                    samus.Inventory.Switch(Equipment.IceBeam, false);
                play.Step();

                bool alive = GodotObject.IsInstanceValid(target) && play.Room.Enemies.Contains(target) && !target.IsDead;
                HitAftermath after = alive ? target.AftermathOfHit : default;
                bool isFrozen = alive && target.IsFrozen;
                string actual = string.Join(",", alive ? "1" : "0", Hex(alive ? target.Health.Current : 0), Hex(isFrozen ? after.StatusUpdates : 0),
                    isFrozen ? "frozen" : "-", Hex(after.FlashUpdates), Hex(after.UnhittableUpdates));
                int ai = Convert.ToInt32(fields[aiColumn], 16);
                string expected = string.Join(",", fields[aliveColumn], fields[healthColumn], (ai & 4) != 0 ? fields[freezeColumn] : "0000",
                    (ai & 4) != 0 ? "frozen" : "-", fields[flashColumn], fields[invColumn]);
                if (actual != expected)
                    throw new CheckFailedException($"{label} frame {frame}: alive, health, freeze, frozen, flash, unhittable expected {expected}, got {actual}.");
            }

            cases++;
        }

        Expect.Equal(120, cases, "the cases played");
    }

    /// <summary>
    /// The Spazer's special attack let loose, and an enemy of 10,000 health put where one of its four lights is once
    /// they have flown 0, 32, 48 or 64 updates, or 32 pixels beside it; and the Plasma Beam's let loose, with two such
    /// enemies put together where one of its lights is once they have flown 8 updates, the first of them stopping a
    /// beam or neither: the enemies' health, flash and how long they cannot be hit, and the lights out, match the
    /// original CPU's on the update they are put there and the 29 after: Classic's Spazer contact and Plasma repeat
    /// (#419 and #420, their probes made again on the original CPU as one, the enemies put where the light is as the
    /// lights have stepped and taking their whole updates as in play, <c>shield-hit-419.zip</c>, 32 and 8 cases). The
    /// probes' enemies were of their own, their AI doing nothing: the check's are Zoomers whose data the check authors to
    /// their health and size, taking hits as a Zoomer does, held off their own movement; one that stops a beam is one of the check's
    /// own kind (<see cref="StoppingZoomer"/>), as the cartridge's enemies flagged to stop a plasma beam do.
    /// </summary>
    [Check]
    public void SpazerAndPlasmaShieldHitsMatchTheCartridge() => RunShieldHits("shield-hit-419.zip", "shield-hit-419.csv", 40);

    /// <summary>
    /// Each of the four special attacks let loose, and an enemy of 10,000 health put where one of its four lights is once
    /// they have flown 8 updates, or 32 pixels beside it, stopping a plasma beam or not: the enemy's health, freeze,
    /// flash and how long it cannot be hit, and the lights out, their places and reach, match the original CPU's on the
    /// update it is put there and the 29 after: Classic's Charge Beam combo contact (#416, its 64 cases, made again on
    /// the original CPU with the Spazer and Plasma contacts' probe, <c>combo-contact-416.zip</c>). The Wave, Ice and
    /// Spazer lights end on the enemy they strike, the Ice light freezing it; the Plasma lights pass it unless it stops a
    /// beam. The enemy is the Spazer and Plasma contacts' (<see cref="SpazerAndPlasmaShieldHitsMatchTheCartridge"/>).
    /// </summary>
    [Check]
    public void ComboContactsMatchTheCartridge() => RunShieldHits("combo-contact-416.zip", "combo-contact-416.csv", 64);

    /// <summary>
    /// Plays a capture of the special attacks' lights meeting enemies of 10,000 health: each case's attack let loose
    /// from play, its lights flown as many updates as its age, and its enemies (two for the Plasma Beam's repeat, else
    /// as its <c>enemies</c> column says) put where its record puts them; the enemies' health, flash and how long they
    /// cannot be hit, and their freeze where the capture writes one, and the lights out, their places and reach, are
    /// compared on every update it records.
    /// </summary>
    private static void RunShieldHits(string zip, string entry, int expectedCases)
    {
        string[] lines = Lines(zip, entry);
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        int[] keys = [Column("family"), Column("age"), Column("light"), Column("beside"), Column("blocking")];
        (int frameColumn, int exColumn, int eyColumn, int countColumn, int lightsColumn) =
            (Column("frame"), Column("ex"), Column("ey"), Column("count"), Column("lightsAt"));
        (int Alive, int Health, int Flash, int Unhittable)[] enemyColumns =
            [(Column("alive"), Column("health"), Column("flash"), Column("inv")), (-1, Column("health1"), Column("flash1"), Column("inv1"))];
        (int enemiesColumn, int freezeColumn, int frozenColumn) =
            (Array.IndexOf(header, "enemies"), Array.IndexOf(header, "freeze"), Array.IndexOf(header, "frozen"));
        var families = new Dictionary<string, string>
        {
            ["wave"] = Equipment.WaveBeam, ["ice"] = Equipment.IceBeam, ["spazer"] = Equipment.Spazer, ["plasma"] = Equipment.PlasmaBeam,
        };

        PixelPosition stood = PixelPosition.FromWhole(128, 128);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = StandingFloor(stood);
        var room = new GlitchRoom("shield_hits", [.. Enumerable.Range(0, 14).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
            Screens = [(int)ScreenScroll.OpenAlignedToTop],
        };

        using var assets = new GlitchAssets();
        System.Text.Json.Nodes.JsonNode data = GlitchAssets.ReadProjectData("enemies/zoomer.json");
        data["health"] = 10_000;
        // The probes ran none of Samus's own updates, so their enemy never touched her; this one does her no harm, so
        // that an enemy put against her does not throw her and the lights circling her with her.
        data["contact_damage"] = 0;
        // The probes' enemy reached 16 pixels each way from its middle. It takes the lights as a Zoomer does, as an
        // enemy of the cartridge's ordinary vulnerabilities does: in full, and unhittable for a while after a plasma hit.
        data["colliders"] = System.Text.Json.Nodes.JsonNode.Parse(
            """{"Body": {"left": -16, "top": -16, "width": 32, "height": 32}, "Hurtbox": {"left": -16, "top": -16, "width": 32, "height": 32}}""");
        string definition = assets.WriteData("shield_target", data);
        int cases = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => string.Join(",", keys.Select(key => cells[key]))))
        {
            string[] key = group.Key.Split(',');
            (string beam, int age, bool blocking) = (families[key[0]], int.Parse(key[1]), key[4] == "1");
            int enemies = enemiesColumn >= 0 ? int.Parse(group.First()[enemiesColumn]) : key[0] == "plasma" ? 2 : 1;
            string label = $"case {group.Key}";
            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(beam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);

            // The enemies wait in view, out of the lights' reach, until they are put where the light is: an enemy put in
            // the room takes its first turn on the update after, and one beyond the view takes none. The Wave lights
            // sweep out to the room's corners, so its enemy waits at the top's middle; the others' at the top-left corner.
            Enemy[] targets = [.. Enumerable.Range(0, enemies).Select(index =>
            {
                Enemy target = blocking && index == 0 ? StoppingZoomer.Make()
                    : Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Enemy>();
                target.Set("DataFile", definition);
                target.Position = PixelPosition.FromWhole((key[0] == "wave" ? 128 : 16) + 16 * index, 16);
                Expect.True(play.Room.Spawn(target), $"{label}: the enemy placed");
                target.HoldOff(100_000);
                return target;
            })];

            // The attack let loose as the charge comes full: its lights take their first step on its update, and the
            // probe's first record is of their step after they have flown as many as the case's age.
            play.Step(Actions.ItemSelect);
            play.Step();
            for (int update = 0; samus.Weapons.ChargedFor < samus.Values.SpecialAttackUpdates; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"{label}: the beam did not charge.");
                play.Step(GameAction.Attack);
            }

            for (int update = 0; update < age; update++)
                play.Step(update == 0 ? [GameAction.Attack] : []);

            PixelPosition at = PixelPosition.FromWhole(int.Parse(group.First()[exColumn]), int.Parse(group.First()[eyColumn]));
            foreach (Enemy target in targets)
                target.Position = at;
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                play.Step(age == 0 && frame == 0 ? [GameAction.Attack] : []);
                var actual = new List<string>();
                var expected = new List<string>();
                for (int index = 0; index < targets.Length; index++)
                {
                    Enemy target = targets[index];
                    bool alive = GodotObject.IsInstanceValid(target) && play.Room.Enemies.Contains(target) && !target.IsDead;
                    HitAftermath after = alive ? target.AftermathOfHit : default;
                    actual.Add($"{Hex(alive ? target.Health.Current : 0)},{Hex(after.FlashUpdates)},{Hex(after.UnhittableUpdates)}");
                    (int _, int health, int flash, int unhittable) = enemyColumns[index];
                    expected.Add($"{fields[health]},{fields[flash]},{fields[unhittable]}");
                    if (index == 0 && freezeColumn >= 0)
                    {
                        bool isFrozen = alive && target.IsFrozen;
                        actual.Add($"{Hex(isFrozen ? after.StatusUpdates : 0)},{(isFrozen ? "frozen" : "-")}");
                        bool recordedFrozen = fields[frozenColumn] == "1";
                        expected.Add($"{(recordedFrozen ? fields[freezeColumn] : "0000")},{(recordedFrozen ? "frozen" : "-")}");
                    }
                }

                actual.Add(Hex(play.Room.Projectiles.Count(projectile => projectile is SpecialAttack && !play.Room.IsLeaving(projectile))));
                expected.Add(fields[countColumn]);

                // Each light's place, as the cartridge's words write it, and how far it reaches each way, in no order.
                actual.Add(string.Join("/", play.Room.Projectiles.Where(projectile => projectile is SpecialAttack && !play.Room.IsLeaving(projectile))
                    .Select(light => $"{light.Position.X.Whole & 0xffff}:{light.Position.Y.Whole & 0xffff}:{light.Area.Width / 2}:{light.Area.Height / 2}").Order(StringComparer.Ordinal)));
                expected.Add(string.Join("/", fields[lightsColumn].Split('/').Where(light => light != "0").Order(StringComparer.Ordinal)));
                if (string.Join(" ", actual) != string.Join(" ", expected))
                    throw new CheckFailedException($"{label} frame {frame}: the enemies' health, flash and unhittable, the lights and their places and reach, expected {string.Join(" ", expected)}, got {string.Join(" ", actual)}.");
            }

            cases++;
        }

        Expect.Equal(expectedCases, cases, $"{entry}: the cases played");
    }

    /// <summary>
    /// The Ice Beam's special attack, let loose facing right or left, with Samus moved across by up to eight pixels
    /// and back over and over: its lights' places match the original CPU's every update of 640, and how many there are:
    /// Classic's Ice combo motion (#417, its native capture <c>ice-combo-417.zip</c>, all 6 sequences, light 0 struck on update 10 or 610 or not at all).
    /// </summary>
    [Check]
    public void IceComboMotionsMatchTheCartridge() =>
        RunComboMotion("ice-combo-417.zip", "ice-combo-417-v1.csv", Equipment.IceBeam, 6, FacingOf, (left, frame) => (128 + frame % 9, 128, FacingOf(left)));

    /// <summary>
    /// The Wave Beam's special attack, let loose facing right or left, with Samus moved across by up to eight pixels
    /// the way she faces and down by up to eight over and over: its lights' places match the original CPU's every
    /// update of 640, and how many there are: Classic's Wave combo motion (#418, its native capture
    /// <c>wave-combo-418.zip</c>, all 6 sequences, light 0 struck on update 10 or 610 or not at all).
    /// </summary>
    [Check]
    public void WaveComboMotionsMatchTheCartridge() =>
        RunComboMotion("wave-combo-418.zip", "wave-combo-418-v2.csv", Equipment.WaveBeam, 6, FacingOf,
            (left, frame) => (128 + (left == 1 ? -1 : 1) * (frame % 9), 128 + frame / 7 % 9, FacingOf(left)));

    /// <summary>
    /// The Spazer's special attack, let loose facing right or left (from 64 lower), with Samus moved across by up to
    /// eight pixels the way she faces and down by up to eight over and over: its lights' places match the original
    /// CPU's every update of 200, and how many there are, through their wheeling, meeting, falling and the trailing
    /// pair's: Classic's Spazer combo motion (#419, its native capture <c>spazer-combo-419.zip</c>, all 6
    /// sequences, light 0 struck on update 10 or 60 or not at all).
    /// </summary>
    [Check]
    public void SpazerComboMotionsMatchTheCartridge() =>
        RunComboMotion("spazer-combo-419.zip", "spazer-combo-419-v1.csv", Equipment.Spazer, 6, FacingOf,
            (left, frame) => (128 + (left == 1 ? -1 : 1) * (frame % 9), 128 + (left == 1 ? 64 : 0) + frame / 7 % 9, FacingOf(left)));

    /// <summary>
    /// The Plasma Beam's special attack, let loose facing right or left, with Samus moved across by up to eight pixels
    /// the way she faces and down by up to eight over and over: its lights' places match the original CPU's every
    /// update of 200, and how many there are: Classic's Plasma combo motion (#420, its native capture
    /// <c>plasma-combo-420.zip</c>, all 6 sequences, light 0 struck on update 10 or 60 or not at all).
    /// </summary>
    [Check]
    public void PlasmaComboMotionsMatchTheCartridge() =>
        RunComboMotion("plasma-combo-420.zip", "plasma-combo-420-v1.csv", Equipment.PlasmaBeam, 6, FacingOf,
            (left, frame) => (128 + (left == 1 ? -1 : 1) * (frame % 9), 128 + frame / 7 % 9, FacingOf(left)));

    /// <summary>
    /// The Wave Beam's special attack let loose facing right with Samus held at (128, 128), or moved across and back by
    /// up to 60 pixels every 120 updates and down and up by up to 10 every 80, or so moved and facing left through the
    /// back half of each 120: its lights' places match the original CPU's every update of 640, and how many there are,
    /// struck on update 10 or 610 or not at all: Classic's Wave combo patterns (#418, its native capture
    /// <c>wave-patterns-418.zip</c>, 9 sequences).
    /// </summary>
    [Check]
    public void WaveComboPatternsMatchTheCartridge() =>
        RunComboMotion("wave-patterns-418.zip", "wave-patterns-418-v1.csv", Equipment.WaveBeam, 9, _ => Facing.Right, (pattern, frame) =>
        {
            int phase = frame % 120, vertical = frame % 80;
            return pattern == 0 ? (128, 128, Facing.Right)
                : (128 + (phase < 60 ? phase : 120 - phase), 128 + (vertical < 40 ? vertical : 80 - vertical) / 4,
                    pattern == 2 && phase >= 60 ? Facing.Left : Facing.Right);
        });

    /// <summary>The way Samus faces in a capture whose first column says she faces left.</summary>
    private static Facing FacingOf(int left) => left == 1 ? Facing.Left : Facing.Right;

    /// <summary>
    /// Plays one of Classic's combo motion captures, of <paramref name="sequences"/> sequences each named by its first
    /// column and the update its light 0 is marked struck on: the special attack of <paramref name="beam"/> let loose
    /// with Samus at (128, 128) facing as <paramref name="facingAtStart"/> says of the first column, then on each update
    /// her place and the way she faces set where the probe's script put her, <paramref name="script"/>, before her
    /// shots step, comparing the lights' places, slot by slot in their order, with the capture's on every
    /// update. The probe let the attack loose and then stepped the lights alone, from its update 0; the game's lead-in
    /// charges the beam with Power Bombs chosen, standing on a floor at her feet, and the attack comes on update 0, the
    /// update after the charge is full, its lights taking their first step on it.
    /// The room is one screen, aligned to its top, so that the view stands at its top, where the probe's did, wherever
    /// the script puts her. Where the probe marked light 0 as having struck something as an update began, the check has
    /// a Zoomer where light 0 is on the update before, for that update alone, as the cartridge's enemies mark a shot in
    /// their pass and the shot goes on its next step; for the Plasma Beam, whose light passes through enemies, one that
    /// stops beams (<see cref="StoppingZoomer"/>). A mark on a light already gone lands on nothing.
    /// </summary>
    private static void RunComboMotion(string zip, string entry, string beam, int sequences, Func<int, Facing> facingAtStart,
        Func<int, int, (int X, int Y, Facing Facing)> script)
    {
        string[] lines = Lines(zip, entry);
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int countColumn, int slotsColumn) = (Column("frame"), Column("count"), Column("slots"));
        PixelPosition stood = PixelPosition.FromWhole(128, 128);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = StandingFloor(stood);
        var room = new GlitchRoom($"combo_motion_{beam}", [.. Enumerable.Range(0, 14).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
            Screens = [(int)ScreenScroll.OpenAlignedToTop],
        };

        using var assets = new GlitchAssets();
        int played = 0;
        var groups = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (First: int.Parse(cells[0]), Hit: int.Parse(cells[1]))).ToList();
        foreach (var group in groups)
        {
            (int first, int hit) = group.Key;

            // The probe marked light 0 as having struck something as the update it names began, as the cartridge's
            // enemies mark a shot that meets them in their pass of the update before, the shot going on its next step.
            // The check has a Zoomer where light 0 is on that update before, for that update alone: the place its
            // sequence with no hit records.
            // A mark on a light already gone lands on nothing, and the sequence is played with no target.
            PixelPosition? struck = null;
            if (hit >= 0)
            {
                string light = groups.Single(other => other.Key == (first, -1)).Single(fields => int.Parse(fields[frameColumn]) == hit - 1)[slotsColumn].Split('/')[0];
                if (light != "0")
                    struck = PixelPosition.FromWhole(Convert.ToInt32(light[..4], 16), Convert.ToInt32(light[4..8], 16));
            }

            Enemy? target = null;
            using var play = new GlitchPlay(room, stood, facingAtStart(first), viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(beam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            string label = $"{entry} case {first},{hit}";
            play.Step(Actions.ItemSelect);
            play.Step();
            for (int update = 0; samus.Weapons.ChargedFor < samus.Values.SpecialAttackUpdates; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"{label}: the beam did not charge.");
                play.Step(GameAction.Attack);
            }

            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                // It is placed a corner of the room away an update before, as an enemy first takes its turns on the update
                // after it is put in the room, and moved where light 0 will be as the update begins.
                if (struck is not null && frame == hit - 2)
                {
                    target = beam == Equipment.PlasmaBeam ? StoppingZoomer.Make() : Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Enemy>();
                    target.Set("DataFile", "enemies/zoomer.json");
                    target.Position = PixelPosition.FromWhole(16, 16);
                    Expect.True(play.Room.Spawn(target), $"{label}: the target placed");
                }
                else if (struck is { } at && target is not null && frame == hit - 1)
                {
                    target.Position = at;
                }
                else if (target is not null && frame == hit)
                {
                    // Killed by the light, it is gone already.
                    if (Godot.GodotObject.IsInstanceValid(target) && play.Room.Enemies.Contains(target))
                        play.Room.Remove(target);
                    target = null;
                }

                (int x, int y, Facing facing) = script(first, frame);
                samus.Position = PixelPosition.FromWhole(x, y);
                samus.Facing = facing;
                samus.Velocity = PixelVelocity.Zero;

                // The attack comes on update 0, the charge full and held: its lights take their first step on it.
                play.Step(frame == 0 ? [GameAction.Attack] : []);
                if (frame == 0)
                    Expect.Equal(1, samus.Inventory.Amount(Amounts.PowerBombs), $"{label}: the Power Bomb the attack spends");

                // Each slot's place as the capture writes it, the first two words of a live slot's record; none for
                // an empty one.
                string expected = string.Join("/", fields[slotsColumn].Split('/').Where(slot => slot != "0").Select(slot => slot[..8]));
                string actual = string.Join("/", play.Room.Projectiles
                    .Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile))
                    .Select(light => $"{Hex(light.Position.X.Whole)}{Hex(light.Position.Y.Whole)}"));
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: the lights' places expected {expected}, got {actual} " +
                        $"(the capture counts {Convert.ToInt32(fields[countColumn], 16)}), the view at {play.Session.Camera.Left},{play.Session.Camera.Top}.");
                }
            }

            played++;
        }

        Expect.Equal(sequences, played, $"{entry}: the sequences");
    }

    /// <summary>
    /// A Zoomer that stops the beams that meet it, as the cartridge's enemies flagged to stop a plasma beam do (an enemy's
    /// property $1000, which Mother Brain, the baby Metroid and Ridley carry): the one kind of target a plasma light is
    /// spent on, in place of those, which come only with their fights.
    /// </summary>
    private sealed partial class StoppingZoomer : Crawler
    {
        /// <inheritdoc/>
        public override bool Stops(Hit hit, Engine.Collision.Collider part) => hit.Carries(new HitKind(HitKinds.Beam));

        /// <summary>One made as the Zoomer's scene makes its own, its parts moved onto this kind.</summary>
        public static StoppingZoomer Make()
        {
            Crawler made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Crawler>();
            var zoomer = new StoppingZoomer { Name = made.Name };
            foreach (Godot.Node part in made.GetChildren())
            {
                made.RemoveChild(part);
                zoomer.AddChild(part);
            }

            made.Free();
            return zoomer;
        }
    }

    /// <summary>
    /// Shinespark crashes one after another, and the beam combos that hold her shots' places: with the Charge Beam and
    /// one or none of the Wave, Ice, Spazer and Plasma beams, two Power Bombs chosen, at (128, 128) on one screen, a
    /// crash played out before (history 1) or not, a combo's lights put out (as Charge, beam and Power Bomb let loose put
    /// them) and aged 0, 580 or 640 updates, and then three horizontal sparks run out of energy at 29, facing either way,
    /// twenty updates apart. A combo holding the places the crash's echoes would be let go into keeps its first echo from
    /// leaving its height, so the next crash's echoes circle once. How many updates each crash holds her matches the
    /// original CPU's: Classic's successive crashes (#466, <c>spark-sequence-466.zip</c>, all 180 crashes of 60 setups). She is
    /// held where each crash leaves her, as the probe ran her shots alone. A combo puts the count of her shots at its four
    /// lights whatever else is out, and the crash goes by that count (<see cref="Engine.Actors.Weapons.PlacesCounted"/>).
    /// The view stands at the room's corner, as the probe's did.
    /// </summary>
    [Check(SplitsCases = true)]
    public void SuccessiveShinesparkCrashesLastAsOnTheCartridge()
    {
        string[] lines = Lines("spark-sequence-466.zip", "spark-sequence-466-v2.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int beamColumn, int leftColumn, int ageColumn, int historyColumn, int sparkColumn) =
            (Column("beam"), Column("left"), Column("age"), Column("history"), Column("spark"));
        var setups = lines.Skip(1).Select(line => line.Split(','))
            .GroupBy(fields => (Beam: int.Parse(fields[beamColumn]), Left: fields[leftColumn] == "1", Age: int.Parse(fields[ageColumn]), History: fields[historyColumn] == "1"))
            .ToList();
        Expect.Equal(60, setups.Count);
        GlitchRoom room = GlitchRoom.Open("spark_sequence", 16, 12, (_, row) => row == 11);
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        foreach ((var setup, int index) in setups.Select((setup, at) => (setup, at)))
        {
            if (!Engine.Tests.CheckShard.Takes(index))
                continue;
            int[] expected = [.. setup.GroupBy(fields => fields[sparkColumn]).OrderBy(spark => spark.Key).Select(spark => spark.Count())];

            // The probe began the first crash on its very next call after the earlier one let its echoes go. A spark
            // flies an update before it crashes, so here the earlier first echo is a step further on: it leaves the
            // screen an update sooner, and the count the circling goes by, which runs up from its leaving (the capture's
            // y3), reaches its end an update sooner. Where no combo holds the echoes' places, that crash is an update shorter.
            if (setup.Key.Beam == 0 && setup.Key.History && setup.Key.Age == 0)
                expected[0]--;
            Facing facing = setup.Key.Left ? Facing.Left : Facing.Right;
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 128), facing, assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            string? beam = setup.Key.Beam switch { 1 => Equipment.WaveBeam, 2 => Equipment.IceBeam, 4 => Equipment.Spazer, 8 => Equipment.PlasmaBeam, _ => null };
            if (beam is not null)
                samus.Inventory.Grant(beam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            samus.Inventory.SetCapacity(Amounts.Energy, 99);

            int Crash()
            {
                samus.Position = PixelPosition.FromWhole(128, 128);
                samus.Velocity = PixelVelocity.Zero;
                samus.Facing = facing;
                samus.Inventory.Restore(Amounts.Energy, 29);
                // The spark's first update of flight finds her energy below what it costs and crashes, as the probe's
                // contact began the crash: the crash's updates are counted from the next.
                samus.ChangeState(ShinesparkState.Launched(setup.Key.Left ? -1 : 1, 0));
                StepWithTheViewStill(play);
                Expect.True(samus.State is ShinesparkState { IsCrashing: true }, "the spark crashes on its first update");
                for (int update = 1; update <= 200; update++)
                {
                    StepWithTheViewStill(play);
                    if (samus.State is not ShinesparkState)
                    {
                        // Held where the crash left her until the next, as the probe kept her: it ran her shots alone,
                        // the view at the room's corner.
                        samus.HoldAsTheyAre(shownStill: false);
                        samus.Position = PixelPosition.FromWhole(128, 128);
                        return update;
                    }
                }

                throw new CheckFailedException("A crash did not end within 200 updates.");
            }

            samus.HoldAsTheyAre(shownStill: false);
            if (setup.Key.History)
                Crash();
            if (beam is not null)
                Expect.True(samus.PutOutSpecialAttack(AbilityOf(beam)), $"the {beam}'s combo is put out");
            for (int update = 0; update < setup.Key.Age; update++)
                StepWithTheViewStill(play);
            var lengths = new List<int>();
            for (int spark = 0; spark < 3; spark++)
            {
                lengths.Add(Crash());
                for (int update = 0; update < 20; update++)
                    StepWithTheViewStill(play);
            }

            if (!lengths.SequenceEqual(expected))
                failures.Add($"beam {setup.Key.Beam} {(setup.Key.Left ? "left" : "right")} age {setup.Key.Age} history {(setup.Key.History ? 1 : 0)}: crash lengths expected {string.Join("/", expected)}, got {string.Join("/", lengths)}");
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// A shinespark crash begun with the count its echoes circle by kept from before at 0, 64, 128 or 192, as an earlier
    /// crash's first echo leaves it (<see cref="Compatibility.CrashOrbitTravel.LeaveHeight"/>): they circle until it
    /// reaches 128, once where it stands there or past. Facing either way, at (128, 128), a horizontal spark run out of
    /// energy at 29: how many updates the crash holds her matches the original CPU's, whose rows end as the finish is
    /// installed, an update before it lets her go: Classic's retained crash count (#466, entry
    /// <c>spark-retained-466-v1.csv</c>, all 8 cases).
    /// </summary>
    [Check]
    public void ShinesparkCrashesFromAKeptCountLastAsOnTheCartridge()
    {
        string[] lines = Lines("spark-sequence-466.zip", "spark-retained-466-v1.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int leftColumn, int retainedColumn) = (Column("left"), Column("retained"));
        GlitchRoom room = GlitchRoom.Open("spark_retained", 16, 12, (_, row) => row == 11);
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Left: fields[leftColumn] == "1", Kept: int.Parse(fields[retainedColumn]))).ToList();
        Expect.Equal(8, cases.Count);
        foreach (var group in cases)
        {
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 128), group.Key.Left ? Facing.Left : Facing.Right, assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Energy, 99);
            samus.Inventory.Restore(Amounts.Energy, 29);
            samus.OrbitTravel.LeaveHeight(group.Key.Kept);
            samus.ChangeState(ShinesparkState.Launched(group.Key.Left ? -1 : 1, 0));
            StepWithTheViewStill(play);
            Expect.True(samus.State is ShinesparkState { IsCrashing: true }, "the spark crashes on its first update");
            int length = 0;
            while (samus.State is ShinesparkState)
            {
                if (++length > 200)
                    throw new CheckFailedException("A crash did not end within 200 updates.");
                StepWithTheViewStill(play);
            }

            if (length != group.Count() + 1)
                failures.Add($"{(group.Key.Left ? "left" : "right")} kept {group.Key.Kept}: crash length expected {group.Count() + 1}, got {length}");
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// The two echoes a shinespark's crash lets go as it ends, from each of the six spark poses (across, up and diagonally
    /// up, facing either way) at (128, 128) on one screen: each flies out from her along the line the spark flew, eight
    /// pixels further each update, and gives its place among her shots back on the update it leaves the screen. Where
    /// each stands, and whether it still holds its place, match the original CPU's on the update it is let go and the 39
    /// after: Classic's echo departure (#466, entry <c>spark-departure-466-v1.csv</c>, all 480 rows). She is held where the
    /// crash left her, as the probe kept her.
    /// </summary>
    [Check]
    public void ShinesparkEchoesDepartAsOnTheCartridge()
    {
        string[] lines = Lines("spark-sequence-466.zip", "spark-departure-466-v1.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int poseColumn, int frameColumn, int slotColumn, int activeColumn, int xColumn, int yColumn) =
            (Column("pose"), Column("frame"), Column("slot"), Column("active"), Column("x"), Column("y"));
        GlitchRoom room = GlitchRoom.Open("spark_departure", 16, 12, (_, row) => row == 11);
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => int.Parse(fields[poseColumn])))
        {
            // The spark poses from $C9: across, up and diagonally up, each facing right then left.
            int pose = group.Key - 0xC9;
            bool left = pose % 2 == 1;
            (int across, int down) = (pose / 2) switch { 0 => (left ? -1 : 1, 0), 1 => (0, -1), _ => (left ? -1 : 1, -1) };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 128), left ? Facing.Left : Facing.Right, assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Energy, 99);
            samus.Inventory.Restore(Amounts.Energy, 29);
            samus.ChangeState(ShinesparkState.Launched(across, down));
            StepWithTheViewStill(play);
            Expect.True(samus.State is ShinesparkState { IsCrashing: true }, "the spark crashes on its first update");
            samus.Position = PixelPosition.FromWhole(128, 128);
            for (int update = 0; samus.State is ShinesparkState; update++)
            {
                if (update == 200)
                    throw new CheckFailedException("A crash did not end within 200 updates.");
                StepWithTheViewStill(play);
            }

            // The probe ran her shots alone after the finish, so she stayed where the crash held her: the game's end of
            // the crash stands her up, her feet kept, and she is put back.
            samus.HoldAsTheyAre(shownStill: false);
            samus.Position = PixelPosition.FromWhole(128, 128);
            string pool = samus.Values.ShinesparkEchoPool;
            int places = samus.Weapons.PlacesIn(pool);
            foreach (var frame in group.GroupBy(fields => int.Parse(fields[frameColumn])).OrderBy(frame => frame.Key))
            {
                if (frame.Key > 0)
                    StepWithTheViewStill(play);
                foreach (string[] fields in frame)
                {
                    int place = int.Parse(fields[slotColumn]) == 3 ? places - 2 : places - 1;
                    PixelPosition? at = samus.Weapons.StandsIn(pool, place, flyingOnly: true);
                    string actual = at is { } echo ? $"1,{Hex(echo.X.Whole)},{Hex(echo.Y.Whole)}" : "0";
                    string expected = fields[activeColumn] == "1" ? $"1,{fields[xColumn]},{fields[yColumn]}" : "0";
                    if (actual != expected && failures.Count < 12)
                        failures.Add($"pose {group.Key:X2} update {frame.Key} slot {fields[slotColumn]}: active,x,y expected {expected}, got {actual}");
                }
            }
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>Plays an update with the view at the room's corner, as the probes' views stood still there.</summary>
    private static void StepWithTheViewStill(GlitchPlay play)
    {
        play.Session.Camera.Place(0, 0);
        play.Step();
    }

    /// <summary>
    /// A combo's lights and a crash's let-go echoes sharing her shots' places, in either order, the Charge Beam and one of
    /// the Wave, Ice, Spazer and Plasma beams, at (128, 128): the combo first, which puts her count of shots at four, so
    /// the crash's finish lets only its second echo go, into the last place; or the crash's finish first, both echoes let
    /// go, and the combo's lights over the first, the second still out, uncounted, and counted off as it leaves. Her count
    /// of shots and what holds the last two places (a light, an echo or nothing) match the original CPU's after each of
    /// the two and on 20 updates after: Classic's shared ownership (#466, entry <c>spark-ownership-466-v1.csv</c>, all
    /// 176 records). The probe moved only the echoes after; here the lights move too.
    /// </summary>
    [Check]
    public void CombosAndCrashEchoesShareHerShotsAsOnTheCartridge() =>
        RunSharedPlaces("spark-ownership-466-v1.csv", "order", 8, (play, samus, beam, finishFirst, record) =>
        {
            // The capture's order 0 is the combo first.
            bool comboFirst = !finishFirst;
            if (comboFirst)
                Expect.True(samus.PutOutSpecialAttack(AbilityOf(beam)), "the combo is put out");
            else
                FinishACrash(play, samus);
            record();
            if (comboFirst)
                FinishACrash(play, samus);
            else
                Expect.True(samus.PutOutSpecialAttack(AbilityOf(beam)), "the combo is put out");
            record();
            for (int update = 0; update < 20; update++)
            {
                StepWithTheViewStill(play);
                record();
            }
        });

    /// <summary>
    /// A crash's finish and then a combo's lights, facing either way, and then her shots reset as she enters a room: her
    /// count of shots is nought and the last two places hold nothing, as the original CPU's reset leaves them. Before and
    /// after, both match: Classic's reset (#466, entry <c>spark-reset-466-v1.csv</c>, all 16 records).
    /// </summary>
    [Check]
    public void RoomsResetCrashEchoesAndCombosAsOnTheCartridge() =>
        RunSharedPlaces("spark-reset-466-v1.csv", "left", 8, (play, samus, beam, left, record) =>
        {
            FinishACrash(play, samus);
            Expect.True(samus.PutOutSpecialAttack(AbilityOf(beam)), "the combo is put out");
            record();
            play.Restart(PixelPosition.FromWhole(128, 128), left ? Facing.Left : Facing.Right);
            record();
        });

    /// <summary>
    /// A crash's finish, a combo's lights over its first echo, and then another crash entered, its energy spent: the new
    /// crash's echoes circle her and hold no places, the light and the earlier second echo keep theirs, and the count of
    /// her shots stays four. On its entry and the five updates after, her count of shots and what holds the last two
    /// places match the original CPU's: Classic's crash reentry (#466, entry <c>spark-reentry-466-v1.csv</c>, all 56
    /// records).
    /// </summary>
    [Check]
    public void CrashesEnteredOverCombosHoldPlacesAsOnTheCartridge() =>
        RunSharedPlaces("spark-reentry-466-v1.csv", "left", 8, (play, samus, beam, left, record) =>
        {
            FinishACrash(play, samus);
            Expect.True(samus.PutOutSpecialAttack(AbilityOf(beam)), "the combo is put out");
            record();
            samus.Position = PixelPosition.FromWhole(128, 128);
            samus.Inventory.Restore(Amounts.Energy, 29);
            samus.ChangeState(ShinesparkState.Launched(left ? -1 : 1, 0));
            StepWithTheViewStill(play);
            Expect.True(samus.State is ShinesparkState { IsCrashing: true }, "the spark crashes on its first update");
            record();
            for (int update = 0; update < 5; update++)
            {
                StepWithTheViewStill(play);
                record();
            }
        });

    /// <summary>Plays a horizontal spark at (128, 128) out of energy at 29 to the end of its crash, the view at the room's corner.</summary>
    private static void FinishACrash(GlitchPlay play, Samus samus)
    {
        samus.Position = PixelPosition.FromWhole(128, 128);
        samus.Inventory.Restore(Amounts.Energy, 29);
        samus.ChangeState(ShinesparkState.Launched(samus.Facing == Facing.Left ? -1 : 1, 0));
        for (int update = 0; samus.State is ShinesparkState; update++)
        {
            if (update == 200)
                throw new CheckFailedException("A crash did not end within 200 updates.");
            StepWithTheViewStill(play);
        }

        samus.HoldAsTheyAre(shownStill: false);
        samus.Position = PixelPosition.FromWhole(128, 128);
    }

    /// <summary>
    /// Plays one of Classic's captures of the last two shot places (<c>spark-sequence-466.zip</c>), each case keyed by its
    /// beam and <paramref name="keyColumn"/> (the order, or the facing), as <paramref name="play"/> plays it, comparing
    /// her count of shots and what holds each of the last two places with the capture's records in turn.
    /// </summary>
    private static void RunSharedPlaces(string entry, string keyColumn, int expectedCases, Action<GlitchPlay, Samus, string, bool, Action> play)
    {
        string[] lines = Lines("spark-sequence-466.zip", entry);
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int beamColumn, int keyAt, int stageColumn, int countColumn, int type3, int type4) =
            (Column("beam"), Column(keyColumn), Column("stage"), Column("count"), Column("type3"), Column("type4"));
        static string Kind(string type) => type switch { "0000" => "none", "8029" => "echo", _ => "light" };
        GlitchRoom room = GlitchRoom.Open("spark_places", 16, 12, (_, row) => row == 11);
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Beam: int.Parse(fields[beamColumn]), Key: fields[keyAt] == "1")).ToList();
        Expect.Equal(expectedCases, cases.Count);
        foreach (var group in cases)
        {
            string beam = group.Key.Beam switch { 1 => Equipment.WaveBeam, 2 => Equipment.IceBeam, 4 => Equipment.Spazer, 8 => Equipment.PlasmaBeam,
                var other => throw new CheckFailedException($"The capture names a beam {other} with no combo.") };
            bool left = keyColumn == "left" && group.Key.Key;
            using var glitch = new GlitchPlay(room, PixelPosition.FromWhole(128, 128), left ? Facing.Left : Facing.Right, assets: assets);
            Samus samus = glitch.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(beam);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 2);
            samus.Inventory.Fill(Amounts.PowerBombs);
            samus.Inventory.SetCapacity(Amounts.Energy, 99);
            string pool = samus.Values.ShinesparkEchoPool;
            int places = samus.Weapons.PlacesIn(pool);
            string Holder(int place)
            {
                Projectile? shot = glitch.Room.Projectiles.FirstOrDefault(projectile => projectile.Launcher == samus && !projectile.HasEnded
                    && !glitch.Room.IsLeaving(projectile) && samus.Weapons.PlaceOf(projectile) == place);
                return shot switch { null => "none", ShinesparkEcho => "echo", SpecialAttack => "light", _ => "shot" };
            }

            var seen = new List<string>();
            play(glitch, samus, beam, group.Key.Key, () => seen.Add($"{Hex(samus.Weapons.PlacesCounted(pool))},{Holder(places - 2)},{Holder(places - 1)}"));
            string[] expected = [.. group.OrderBy(fields => int.Parse(fields[stageColumn])).Select(fields => $"{fields[countColumn]},{Kind(fields[type3])},{Kind(fields[type4])}")];
            int differs = Enumerable.Range(0, Math.Max(expected.Length, seen.Count)).FirstOrDefault(at => at >= expected.Length || at >= seen.Count || expected[at] != seen[at], -1);
            if (differs >= 0)
                failures.Add($"beam {group.Key.Beam} {keyColumn} {(group.Key.Key ? 1 : 0)} record {differs}: count,place 3,place 4 expected {(differs < expected.Length ? expected[differs] : "none")}, got {(differs < seen.Count ? seen[differs] : "none")}");
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }
}
