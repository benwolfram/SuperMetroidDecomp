using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// When her body strikes as the cartridge's does, glitches included: Classic's technique verifications, each against
/// the original CPU's records its capture keeps.
/// </summary>
public sealed class BodyPowerChecks
{
    /// <summary>What she is doing as her movement begins, as the capture's pose and animation frame name it.</summary>
    private enum Doing
    {
        /// <summary>A spin jump.</summary>
        Spin,

        /// <summary>The screw attack's spin.</summary>
        ScrewSpin,

        /// <summary>A wall jump's launch, before its spin.</summary>
        WallJumpLaunch,

        /// <summary>A wall jump gone into the plain spin or the space jump's.</summary>
        WallJumpSpin,

        /// <summary>A wall jump gone into the screw attack's spin.</summary>
        WallJumpScrewSpin,

        /// <summary>An ordinary jump.</summary>
        Jump,
    }

    /// <summary>
    /// A spin striking an enemy as the Screw Attack or as the pseudo screw, charged for 120 updates and safe from harm
    /// for nine, over the update that makes her body the attack and the enemy's turn that meets it: what it takes from the enemy, what is left of her charge, and whether she is still safe, match the
    /// original CPU's touch of an enemy vulnerable to it in full or not at all. The pseudo screw spends her charge on
    /// any enemy it touches, harmed or not, and does 200; the Screw Attack keeps the charge and does 2,000; a blow that
    /// harms ends her safety. Classic's pseudo screw touch (#421, its native capture <c>pseudo-touch-421.zip</c>, the
    /// handler run on a made-up enemy of 5,000 health at vulnerabilities 0, 1, 2 and $82). The game's enemies are real
    /// ones whose touch is the cartridge's generic one: a Jet Ripper, harmed in full by the Screw Attack and not at all
    /// by the pseudo screw; a Boyon, the other way about; a Fune, harmed by neither. (An enemy with a touch of its own,
    /// as a baby turtle's turning away from her, never reaches this touch, and spends no charge.) No enemy of the game takes half from her body, the capture's
    /// vulnerability 1, and $82 is 2 with the bit that keeps an enemy from freezing, which a body's blow never does:
    /// the capture's own records show it the same as 2. A blow of 2,000 destroys the Jet Ripper, so the check takes
    /// what the blow would do as no more than the health the enemy had.
    /// </summary>
    [Check]
    public void APseudoScrewsTouchMatchesTheCartridge()
    {
        // contact,vulnerability,health,flash,ai,flare,chargePalette,flareFrame,flareTimer,invincibility,knockback
        string[] lines = Lines("pseudo-touch-421.zip", "pseudo-touch-421-v1.csv");
        Expect.Equal("contact,vulnerability,health,flash,ai,flare,chargePalette,flareFrame,flareTimer,invincibility,knockback", lines[0]);
        var records = lines[1..].Select(line => line.Split(',')).ToDictionary(fields => (fields[0], fields[1]));
        foreach (string contact in new[] { "3", "4" })
            Expect.Equal(string.Join(",", records[(contact, "02")][2..]), string.Join(",", records[(contact, "82")][2..]));

        // Each enemy with the place its room puts it, where she begins, so that it is in view and acts.
        (string Room, string Enemy, PixelPosition At, string ScrewVulnerability, string PseudoVulnerability)[] enemies =
        [
            ("res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "JetRipper", PixelPosition.FromWhole(108, 1014), "02", "00"),
            ("res://game/rooms/brinstar/alpha_power_bomb.tscn", "Boyon", PixelPosition.FromWhole(600, 168), "00", "02"),
            ("res://game/rooms/norfair/double_chamber.tscn", "Fune", PixelPosition.FromWhole(48, 208), "00", "00"),
        ];
        foreach (var (roomPath, name, at, screwVulnerability, pseudoVulnerability) in enemies)
        {
            foreach (bool screw in new[] { true, false })
            {
                string[] expected = records[(screw ? "3" : "4", screw ? screwVulnerability : pseudoVulnerability)];
                using var play = new GlitchPlay(roomPath, at, Facing.Right);
                Samus samus = play.Samus;
                Enemy enemy = play.Room.Enemies.Single(found => found.Name == name);
                foreach (Enemy other in play.Room.Enemies.Where(found => found != enemy).ToList())
                    play.Room.Remove(other);
                samus.Inventory.Grant(Equipment.ChargeBeam);
                if (screw)
                    samus.Inventory.Grant(Equipment.ScrewAttack);

                // Her charge built up to the probe's, kept from harm meanwhile, beside the enemy.
                samus.BeInvincibleFor(1000);
                samus.Position = enemy.Position;
                for (int update = 0; update < 120; update++)
                {
                    samus.Position = enemy.Position;
                    play.Step(GameAction.Attack);
                }
                Expect.Equal(120, samus.Weapons.ChargedFor);

                // A spin through it, with the attack let go and her safety the probe's: its movement makes her body the
                // attack, and the enemy's own turn of the next update meets it, as the cartridge's enemies go by what
                // her last movement left.
                samus.ChangeState(new SpinJumpingState(SpinJumpingState.Start.FromGround));
                samus.BeInvincibleFor(9);
                play.HoldAlready(GameAction.Jump);
                int before = enemy.Health.Current;
                for (int update = 0; update < 2; update++)
                {
                    samus.Position = enemy.Position;
                    play.Step(GameAction.Jump);
                }
                bool destroyed = play.Room.IsLeaving(enemy) || !play.Room.Enemies.Contains(enemy);
                int taken = before - (destroyed ? 0 : enemy.Health.Current);
                int wouldTake = Math.Min(5000 - Convert.ToInt32(expected[2], 16), before);
                // A blow that harms ends her safety in the touch itself. Where it harms nothing the touch leaves her safety
                // alone, and whether she stays safe is the enemies' pass's to say, which ends it first for an enemy whose
                // touch it does not withhold (Classic: ResolveOrdinarySamusContact): that is not this capture's.
                bool harms = expected[9] == "0000";
                string actual = $"took {taken}, charge {samus.Weapons.ChargedFor}" + (harms ? $", safe {samus.IsInvincible}" : "");
                string wanted = $"took {wouldTake}, charge {Convert.ToInt32(expected[5], 16)}" + (harms ? ", safe False" : "");
                if (actual != wanted)
                    throw new CheckFailedException($"{name} struck as the {(screw ? "Screw Attack" : "pseudo screw")}: expected {wanted}, got {actual}.");
            }
        }
    }

    /// <summary>
    /// An enemy's shot on her, her body no attack, the Screw Attack or the pseudo screw, safe from harm or not: whether
    /// it hurts her, whether the shot lives on, and whether her charge is kept match the original CPU's. While her body
    /// is any attack, the pseudo screw among them, or she is safe, no shot is tried against her: it passes, alive, and
    /// her charge stands; otherwise it hurts her and is spent. Classic's enemy shots against the pseudo screw (#421, its
    /// native capture <c>pseudo-projectile-421.zip</c>, the pass run on a made-up shot over her, charged for 120). The
    /// game's shot is a real one, a fireball of Double Chamber's Fune, which is spent where it hurts, as the capture's
    /// shot that does not last; the capture's other shots, lasting, harmless or beside her, are its own.
    /// </summary>
    [Check]
    public void AnEnemysShotPassesHerBodyAsAnAttackAsOnTheCartridge()
    {
        // contact,inv,persist,disabled,offset,radius,health,timer,knock,flare,id,list,listTimer
        string[] lines = Lines("pseudo-projectile-421.zip", "pseudo-projectile-421-v1.csv");
        Expect.Equal("contact,inv,persist,disabled,offset,radius,health,timer,knock,flare,id,list,listTimer", lines[0]);
        var records = lines[1..].Select(line => line.Split(','))
            .Where(fields => fields[2] == "0" && fields[3] == "0" && fields[4] == "0" && fields[5] == "0404")
            .ToDictionary(fields => (fields[0], fields[1] == "1"));
        Expect.Equal(6, records.Count);

        foreach (((string contact, bool safe), string[] expected) in records)
        {
            PixelPosition beside = PixelPosition.FromWhole(120, 208);
            using var play = new GlitchPlay("res://game/rooms/norfair/double_chamber.tscn", beside, Facing.Left);
            Samus samus = play.Samus;
            Enemy fune = play.Room.Enemies.Single(found => found.Name == "Fune");
            foreach (Enemy other in play.Room.Enemies.Where(found => found != fune).ToList())
                play.Room.Remove(other);
            // The room's heat is none of the probe's: the Varia Suit keeps it off her.
            foreach (string equipment in new[] { Equipment.ChargeBeam, Equipment.VariaSuit })
                samus.Inventory.Grant(equipment);
            if (contact == "3")
                samus.Inventory.Grant(Equipment.ScrewAttack);

            // Her charge built, kept from harm meanwhile, held level with the Fune so that it is in view and acts,
            // until it has spat a fireball and the fireball is well clear of it, so that only the shot meets her.
            samus.BeInvincibleFor(1000);
            Projectile? shot = null;
            for (int update = 0; shot is null || samus.Weapons.ChargedFor < 120 || Math.Abs(shot.Position.X.Whole - fune.Position.X.Whole) < 48; update++)
            {
                if (update == 1000)
                    throw new CheckFailedException($"In 1,000 updates: fireball {(shot is null ? "none" : "spat")}, charge {samus.Weapons.ChargedFor}, she in {samus.State.GetType().Name} at {samus.Position}, the Fune at {fune.Position}, shots {play.Room.Projectiles.Count}.");
                samus.Position = beside;
                play.Step(GameAction.Attack);
                shot ??= play.Room.Projectiles.FirstOrDefault(projectile => projectile.Side != HitSide.Player);
            }

            // On it: no attack of her body, standing with the attack still held; or a spin with the attack let go,
            // whose charge stands.
            GameAction[] held = [GameAction.Attack];
            if (contact != "0")
            {
                samus.ChangeState(new SpinJumpingState(SpinJumpingState.Start.FromGround));
                play.HoldAlready(GameAction.Attack, GameAction.Jump);
                held = [GameAction.Jump];
            }
            samus.BeInvincibleFor(safe ? 9 : 0);
            samus.Position = shot.Position;
            int energy = samus.Inventory.Amount(Amounts.Energy);
            play.Step(held);
            bool alive = play.Room.Projectiles.Contains(shot) && !play.Room.IsLeaving(shot);
            int lost = energy - samus.Inventory.Amount(Amounts.Energy);
            string actual = $"hurt {lost > 0}, shot alive {alive}, charge kept {samus.Weapons.ChargedFor > 0}";
            string wanted = $"hurt {expected[6] != "0063"}, shot alive {expected[10] != "0000"}, charge kept {expected[9] == "0078"}";
            if (actual != wanted)
            {
                play.Step(held);
                bool later = play.Room.Projectiles.Contains(shot) && !play.Room.IsLeaving(shot);
                throw new CheckFailedException($"Contact {contact}, safe {safe}: expected {wanted}, got {actual} (lost {lost}); the shot alive an update later {later}.");
            }
        }
    }

    /// <summary>
    /// A shown enemy nowhere near her taking its turn while her body is no attack, the Screw Attack or the pseudo screw,
    /// she safe from harm for nine updates or not: whether she is still safe after it matches the original CPU's. While
    /// her body is an attack, the turn of any enemy that shows a picture ends her safety before it looks for a touch,
    /// though the two never meet. Classic's collision entries (#421, its native captures <c>pseudo-reset-421.zip</c> and
    /// <c>pseudo-extended-reset-421.zip</c>, the cartridge's ordinary and frame-hitbox entries run on a made-up enemy far
    /// from her). The game's enemy is a real Boyon, a hundred pixels off. The captures' enemy showing no frame keeps her
    /// safe, as the game's showing no picture does; their frame-hitbox enemy whose touch is withheld keeps her safe too,
    /// and the cartridge withholds the touch only of parts of bosses whose bodies end her safety all the same, or of
    /// things the game makes as room objects, never enemies: no lone enemy of the game is one.
    /// </summary>
    [Check]
    public void AShownEnemysTurnEndsHerSafetyWhileHerBodyIsAnAttack()
    {
        string[] ordinary = Lines("pseudo-reset-421.zip", "pseudo-reset-421-v1.csv");
        string[] extended = Lines("pseudo-extended-reset-421.zip", "pseudo-extended-reset-421-v2.csv");
        Expect.Equal("contact,map,noop,invincibility,result", ordinary[0]);
        Expect.Equal("contact,map,noop,invincibility,result", extended[0]);
        // A shown enemy with a touch of its own: the same in both entries.
        var records = ordinary[1..].Concat(extended[1..]).Select(line => line.Split(','))
            .Where(fields => fields[1] == "1" && fields[2] == "0")
            .GroupBy(fields => (fields[0], fields[3]))
            .ToDictionary(group => group.Key, group => group.Select(fields => fields[4]).Distinct().Single());
        Expect.Equal(6, records.Count);

        PixelPosition boyonAt = PixelPosition.FromWhole(600, 168), beside = PixelPosition.FromWhole(500, 168);
        foreach (((string contact, string safety), string result) in records)
        {
            using var play = new GlitchPlay("res://game/rooms/brinstar/alpha_power_bomb.tscn", beside, Facing.Right);
            Samus samus = play.Samus;
            Enemy boyon = play.Room.Enemies.Single(found => found.Name == "Boyon");
            foreach (Enemy other in play.Room.Enemies.Where(found => found != boyon).ToList())
                play.Room.Remove(other);
            samus.Inventory.Grant(Equipment.ChargeBeam);
            if (contact == "3")
                samus.Inventory.Grant(Equipment.ScrewAttack);

            // Her charge built, kept from harm meanwhile, held off from the Boyon.
            samus.BeInvincibleFor(1000);
            for (int update = 0; update < 120; update++)
            {
                samus.Position = beside;
                boyon.Position = boyonAt;
                play.Step(GameAction.Attack);
            }

            // Standing with the attack held, her body no attack; or a spin with the attack let go. Its movement makes
            // her body the attack, and the Boyon's turn of the next update meets it.
            GameAction[] held = [GameAction.Attack];
            if (contact != "0")
            {
                samus.ChangeState(new SpinJumpingState(SpinJumpingState.Start.FromGround));
                play.HoldAlready(GameAction.Attack, GameAction.Jump);
                held = [GameAction.Jump];
            }
            samus.BeInvincibleFor(int.Parse(safety, System.Globalization.CultureInfo.InvariantCulture));
            for (int update = 0; update < 2; update++)
            {
                samus.Position = beside;
                boyon.Position = boyonAt;
                play.Step(held);
            }
            bool safe = result != "0000";
            if (samus.IsInvincible != safe)
                throw new CheckFailedException($"Contact {contact}, safe for {safety}: expected her {(safe ? "safe" : "not safe")} after the Boyon's turn, got the other.");
        }
    }

    /// <summary>The liquid's surface, a room's pixel row, that each case puts the top of her body about.</summary>
    private const int Surface = 400;

    /// <summary>
    /// A spin, the screw attack's spin, a wall jump's launch, its spin and its screw spin, and an ordinary jump, each
    /// charged for 59, 60 or 120 updates, with and without the Gravity Suit, in air, water, lava or acid whose surface
    /// is a pixel above the top of her body, at it or a pixel below, the water let in or held back: what her body
    /// strikes as on that update's movement matches the original CPU's in every case. A spin strikes as the pseudo
    /// screw, charged, and the screw spin as the Screw Attack, unless she is wholly under a liquid that hinders her; a
    /// wall jump strikes once its spin is shown, whatever the liquid; an ordinary jump never does. Classic's pseudo
    /// screw at a liquid's surface (#421, its native capture <c>pseudo-liquid-421.zip</c>, 5,760 records of one
    /// movement each from a seeded pose and animation frame). The game reaches each pose by play: the charge built by
    /// holding the attack standing, the wall jump's spin by its launch, the screw spin by the Screw Attack switched on. The
    /// probe's option that held water back is the room's liquid held back; for lava and acid that option is their heat
    /// haze, which strikes nothing.
    /// </summary>
    [Check]
    public void APseudoScrewAtALiquidsSurfaceMatchesTheCartridge()
    {
        // pose,anim,charge,gravity,medium,offset,disabled,contact
        string[] lines = Lines("pseudo-liquid-421.zip", "pseudo-liquid-421-v1.csv");
        Expect.Equal("pose,anim,charge,gravity,medium,offset,disabled,contact", lines[0]);
        var records = lines[1..].Select(line => line.Split(',')).ToList();
        Expect.Equal(5760, records.Count);

        var cases = records.GroupBy(fields =>
        {
            int pose = Convert.ToInt32(fields[0], 16), anim = int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture);
            Doing doing = pose switch
            {
                0x19 or 0x1A => Doing.Spin,
                0x81 or 0x82 => Doing.ScrewSpin,
                0x83 or 0x84 => anim < 3 ? Doing.WallJumpLaunch : anim < 23 ? Doing.WallJumpSpin : Doing.WallJumpScrewSpin,
                0x4D or 0x4E => Doing.Jump,
                _ => throw new InvalidOperationException($"The capture's pose {fields[0]} is none the check knows."),
            };
            int medium = int.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture);
            return (Doing: doing, Left: (pose & 1) == 0, Charge: int.Parse(fields[2], System.Globalization.CultureInfo.InvariantCulture),
                Gravity: fields[3] == "1", Medium: medium, Offset: int.Parse(fields[5], System.Globalization.CultureInfo.InvariantCulture),
                HeldBack: medium == 1 && fields[6] == "1");
        }).ToList();

        using var assets = new GlitchAssets();
        foreach (var room in cases.GroupBy(found => (found.Key.Medium, found.Key.HeldBack)))
        {
            // A ledge above the liquid, clear of the column each case is played in, to build the charge on dry.
            GlitchRoom built = GlitchRoom.Open($"pseudo_liquid_{room.Key.Medium}_{room.Key.HeldBack}", 16, 32,
                (column, row) => row == 31 || (row == 12 && column < 5)) with
            {
                Liquid = room.Key.Medium switch
                {
                    0 => null,
                    1 => ("liquids/water.json", Surface),
                    2 => ("liquids/lava.json", Surface),
                    3 => ("liquids/acid.json", Surface),
                    _ => throw new InvalidOperationException($"The capture's medium {room.Key.Medium} is none the check knows."),
                },
                LiquidHeldBack = room.Key.HeldBack,
            };
            using var play = new GlitchPlay(built, PixelPosition.FromWhole(128, 400), Facing.Right, assets: assets);
            Samus samus = play.Samus;
            foreach (string equipment in new[] { Equipment.ChargeBeam, Equipment.GravitySuit, Equipment.ScrewAttack })
                samus.Inventory.Grant(equipment);
            int standing = play.RestingY(40, 0);

            foreach (var found in room)
            {
                var key = found.Key;
                play.Restart(PixelPosition.FromWhole(40, standing), key.Left ? Facing.Left : Facing.Right);
                // Each case starts with her energy full, as each of the probe's did: the harm of the cases before is not hers.
                samus.Inventory.Fill(Amounts.Energy);
                // Her attack let go on an update of its own, so no charge is carried from the case before.
                play.Step();
                Expect.Equal(0, samus.Weapons.ChargedFor);
                samus.Inventory.Switch(Equipment.GravitySuit, key.Gravity);
                samus.Inventory.Switch(Equipment.ScrewAttack, key.Doing is Doing.ScrewSpin or Doing.WallJumpScrewSpin);

                // The charge counts the updates the attack is held standing. A spin and a wall jump leave it standing as
                // it is with the attack let go, as the probe let it go, holding only the jump; in a wall jump the
                // attack held would turn it into a jump with her arm out. An ordinary jump keeps the attack held, and
                // its update counts it before she moves.
                bool counts = key.Doing == Doing.Jump;
                GameAction[] held = counts ? [GameAction.Attack, GameAction.Jump] : [GameAction.Jump];
                for (int update = 0; update < key.Charge - (counts ? 1 : 0); update++)
                    play.Step(GameAction.Attack);
                int charged = samus.Weapons.ChargedFor;
                int launch = key.Doing is Doing.WallJumpSpin or Doing.WallJumpScrewSpin ? samus.Values.WallJumpLaunchPictures.Sum() + 1 : 0;

                if (key.Doing is Doing.WallJumpLaunch or Doing.WallJumpSpin or Doing.WallJumpScrewSpin)
                {
                    // Launched in the air above the liquid, the spin it goes into is chosen there.
                    samus.Position = PixelPosition.FromWhole(128, 200);
                    samus.ChangeState(new WallJumpingState());
                    // The jump is held already, as after the press that launched it, and as the probe held it.
                    play.HoldAlready(GameAction.Attack, GameAction.Jump);
                    for (int update = 0; update < launch; update++)
                        play.Step(held);
                    charged = samus.Weapons.ChargedFor;
                    // The launch's case moves on the update the wall jump begins, before any of it has been counted.
                    string? look = key.Doing switch
                    {
                        Doing.WallJumpSpin => "wall_jump_spinning",
                        Doing.WallJumpScrewSpin => "wall_jump_screw",
                        _ => null,
                    };
                    if (samus.WallJumpLook != look)
                        throw new CheckFailedException($"Case {key}: after {launch} updates of the wall jump she is in {samus.State.GetType().Name} at {samus.Position}, looking {samus.WallJumpLook ?? "as no wall jump"}; expected {look ?? "no wall jump yet"}.");
                }
                else
                {
                    samus.ChangeState(key.Doing switch
                    {
                        Doing.Spin or Doing.ScrewSpin => new SpinJumpingState(SpinJumpingState.Start.FromGround),
                        Doing.Jump => new JumpingState(),
                        _ => throw new InvalidOperationException($"No seeding for {key.Doing}."),
                    });
                }

                // The top of her body a pixel below the surface, at it, or a pixel above it.
                samus.Position = PixelPosition.FromWhole(128, Surface - key.Offset + samus.HalfHeight);
                play.HoldAlready(launch > 0 ? held : [GameAction.Attack, GameAction.Jump]);
                play.Step(held);
                if (samus.Weapons.ChargedFor != key.Charge)
                    throw new CheckFailedException($"Case {key}: charged {samus.Weapons.ChargedFor} after its update, {charged} before it, in {samus.State.GetType().Name}; expected {key.Charge}.");
                bool screw = samus.Power(HitKinds.ScrewAttack) is { IsActive: true }, pseudo = samus.Power(HitKinds.ChargedSpin) is { IsActive: true };
                if (screw && pseudo)
                    throw new CheckFailedException($"Case {key}: she struck as the Screw Attack and the pseudo screw at once.");
                string actual = screw ? "0003" : pseudo ? "0004" : "0000";
                foreach (string[] fields in found)
                {
                    if (fields[7] != actual)
                        throw new CheckFailedException($"pseudo-liquid-421.zip record {string.Join(",", fields[..7])} ({key}): contact expected {fields[7]}, got {actual}.");
                }
            }
        }
    }
}
