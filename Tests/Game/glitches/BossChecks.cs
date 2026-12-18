using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// The bosses' fights as the cartridge's go, glitches included: Classic's technique verifications, each against the
/// original CPU's records its capture keeps.
/// </summary>
public sealed class BossChecks
{
    /// <summary>
    /// Phantoon's fight from his room's start: Up held, a turn right, a jump and two missiles up into his opening, then
    /// from 1640, 1650 or 1660 the way left held and a missile tried every 8 to 12 updates, with a jump held for 20 or
    /// none. Classic's Phantoon Doppler barrage (#400, its native capture <c>phantoon-doppler-native-01.csv</c>, 30
    /// cases); compared as <see cref="RunPhantoonFights"/> says.
    /// </summary>
    [Check]
    public void PhantoonDopplerBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-doppler-native-01.csv", 30);

    /// <summary>
    /// The barrage begun at 1680 or 1710, every 9 to 11 updates, standing, or after a jump held for 20: a fourth hit
    /// after his eye begins to close keeps it open on the cartridge. Classic's Phantoon damage windows (#400,
    /// <c>phantoon-window-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonDamageWindowsMatchTheCartridge() => RunPhantoonFights("phantoon-window-native-01.csv", 4);

    /// <summary>
    /// With 1,000 or 1,001 health left him, four missiles into his opening and a Super Missile selected and fired at
    /// 1720 or 1721: 600 of it on 600 left kills him in his swoop, on 601 enrages him, and a shot an update late misses
    /// his window. Classic's Phantoon Super Missile finisher (#400, <c>phantoon-finisher-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonFinishersMatchTheCartridge() =>
        RunPhantoonFights("phantoon-finisher-native-01.csv", 4, (key, samus, phantoon) =>
        {
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            phantoon.Health.Take(phantoon.Health.Current - key[1]);
        });

    /// <summary>
    /// The first missile of a spaced pattern at 1640 to 1700, the barrage every 10 or 11 updates from 80 after it, with
    /// the way left held throughout, from the barrage, every other ten updates, or one update only. Classic's Phantoon
    /// spaced-shot movement (#400, <c>phantoon-pattern-native-01.csv</c>, 56 cases).
    /// </summary>
    [Check]
    public void PhantoonSpacedShotMovementMatchesTheCartridge() => RunPhantoonFights("phantoon-pattern-native-01.csv", 56);

    /// <summary>
    /// The barrage from 1680 every 10 or 11 updates, the way left held from 1705 or 1710: a fourth hit moving keeps his
    /// eye open. Classic's Phantoon moving barrage (#400, <c>phantoon-moving-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonMovingBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-moving-native-01.csv", 4);

    /// <summary>
    /// One missile at 1565 from a jump let go at 1566 or 1574, and nothing after: her height as he steers his swoop
    /// takes him back into the room 19 pixels apart. Classic's Phantoon return (#400,
    /// <c>phantoon-return-native-01.csv</c>, 2 cases).
    /// </summary>
    [Check]
    public void PhantoonReturnsMatchTheCartridge() => RunPhantoonFights("phantoon-return-native-01.csv", 2);

    /// <summary>
    /// The opening's flames cleared with the beam, missiles selected after, two into his tracking eye and two spaced
    /// into his swoop, then the barrage from 1700 standing, walking, or in a two-update stutter, every 9 to 11 updates.
    /// Classic's Phantoon spaced and stuttered barrages (#400, <c>phantoon-spaced-native-a.csv</c>, 5 cases).
    /// </summary>
    [Check]
    public void PhantoonStutteredBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-spaced-native-a.csv", 5);

    /// <summary>
    /// With 500, 700 or 2,500 health left him and the X-ray Scope had, a missile into his opening, the Super Missile
    /// selected, and one fired at 1576, 1577 or 1578: a Super Missile on the update his window opens skips his rage.
    /// Classic's Phantoon enrage skip (#401, <c>phantoon-enrage-native-01.csv</c>, 9 cases).
    /// </summary>
    [Check]
    public void PhantoonEnrageSkipsMatchTheCartridge() =>
        RunPhantoonFights("phantoon-enrage-native-01.csv", 9, (key, samus, phantoon) =>
        {
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            phantoon.Health.Take(phantoon.Health.Current - key[1]);
        });

    /// <summary>
    /// With the X-ray Scope and the Charge Beam, the Plasma Beam or not, a missile into his opening, the beam charged
    /// for 90 updates and let go at one of six updates about his window, and then, but in one case, the scope held up
    /// for 60 of every 64 updates once the shot has hit: the charged Plasma's hits as the scope stops time. Classic's
    /// X-Plasma on Phantoon (#402, <c>phantoon-fired-native-final.csv</c>, 8 cases).
    /// </summary>
    [Check]
    public void PhantoonXPlasmaMatchesTheCartridge() =>
        RunPhantoonFights("phantoon-fired-native-final.csv", 8, (key, samus, phantoon) =>
        {
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.Grant(Equipment.ChargeBeam);
            if (key[2] == 1)
                samus.Inventory.Grant(Equipment.PlasmaBeam);
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
        });

    /// <summary>
    /// Charged Plasma let go at 296 or 304 updates into Botwoon's room, from 192 facing right with the X-ray Scope, the
    /// Charge and Plasma Beams and 999 energy, then the scope held up for 60 of every 64 updates once it has hit: once
    /// late, the shot passes him; on time, it stays in his head and hits each time the scope lets time run. Classic's
    /// X-Plasma on Botwoon (#402, <c>botwoon-fired-native-final.csv</c>, 2 cases).
    /// </summary>
    [Check]
    public void BotwoonXPlasmaMatchesTheCartridge() => RunBossFights("botwoon-fired-native-final.csv", 2, BotwoonFight);

    /// <summary>
    /// The Hyper Beam fired at Botwoon at 296 or 300 updates, with the scope then held as for the charged Plasma, or not:
    /// the Hyper Beam's shot stays in his head as a charged Plasma's does. Classic's Hyper X-Plasma on Botwoon (#402,
    /// <c>botwoon-hyper-native-1.csv</c>, 3 cases).
    /// </summary>
    [Check]
    public void BotwoonHyperXPlasmaMatchesTheCartridge() =>
        RunBossFights("botwoon-hyper-native-1.csv", 3, BotwoonFight with { Equip = samus => { BotwoonFight.Equip(samus); DrainedState.GiveHyperBeam(samus); } });

    /// <summary>
    /// Charged Plasma let go at 1574 to 1581 updates into Draygon's room, from 256,443 facing right with the Gravity
    /// Suit, the X-ray Scope, the Charge and Plasma Beams and 999 energy, Up held, then the scope held up for 60 of
    /// every 64 updates once it has hit, but in one case: his swoops, his cannons' shots and his hits match. Classic's
    /// X-Plasma on Draygon (#402, <c>draygon-fired-native-effects.csv</c>, 5 cases).
    /// </summary>
    [Check]
    public void DraygonXPlasmaMatchesTheCartridge() => RunBossFights("draygon-fired-native-effects.csv", 5, DraygonFight);

    /// <summary>
    /// An uncharged Plasma shot at 16 or 17 updates into the Metal Pirates' room, from 328 facing right with the Varia
    /// Suit, the X-ray Scope, the Plasma Beam and 999 energy, at the steel Pirate to her left, then the scope held up
    /// for 60 of every 64 updates once it has hit, but in one case: on time, the shot stays in him and hits again as
    /// the scope lets time run; an update late, it does not. Classic's X-Plasma on a steel Pirate (#402, its native
    /// capture <c>steel-fired-native.csv</c>, 3 cases, made again from Classic's probe
    /// <c>native-steel-fired-probe.h</c> on the original CPU, whose capture was not kept).
    /// </summary>
    [Check]
    public void SteelPirateXPlasmaMatchesTheCartridge() => RunBossFights("steel-fired-native.csv", 3, SteelPirateFight);

    /// <summary>
    /// The angle the enemies aim by, from a place to a point at 225 offsets across and down, from nothing and a pixel
    /// to 255, 256, 260 and 512 either way and the words' ends: the angle matches the original CPU's routine ($A0:C0AF),
    /// whose division reads only a byte of an offset of 256 or more and answers a division by nothing with $FFFF.
    /// The cartridge's angle counts from up, clockwise; the game's from right, toward up. Classic's enemy angle
    /// division (#402, its native capture <c>enemy-angle-402.csv</c>).
    /// </summary>
    [Check]
    public void EnemyAimMatchesTheCartridge()
    {
        string[] lines = Lines("boss-x-plasma-402.zip", "enemy-angle-402.csv");
        Expect.Equal("x,y,angle", lines[0]);
        foreach (string[] fields in lines.Skip(1).Select(line => line.Split(',')))
        {
            (int across, int down, int angle) = (int.Parse(fields[0]), int.Parse(fields[1]), int.Parse(fields[2]));
            Expect.Equal(angle, Turns.Wrap(Turns.PerTurn / 4 - Compatibility.CartridgeAngles.AimAngle(across, down)), $"the aim at {across},{down}");
        }

        Expect.Equal(226, lines.Length, "the capture's rows");
    }

    /// <summary>A boss's room as Classic's probes set it up: where Samus stands facing right, the view, what she has, and the boss.</summary>
    private sealed record BossFight(string Room, PixelPosition At, (int X, int Y) View, Action<Samus> Equip, Func<Room, Enemy> Boss);

    /// <summary>Phantoon's room: Samus at 128,187 with the Varia Suit, no beams, 100 missiles and 999 energy.</summary>
    private static BossFight PhantoonFight { get; } = new("rooms/wrecked_ship/phantoon.room", PixelPosition.FromWhole(128, 187), (32, 21),
        samus =>
        {
            samus.Inventory.Grant(Equipment.VariaSuit);
            Fill(samus, Amounts.Energy, 999);
            Fill(samus, Amounts.Missiles, 100);
        },
        room => room.Enemies.OfType<Phantoon>().Single());

    /// <summary>Botwoon's room: Samus at 192,187 with the X-ray Scope, the Charge and Plasma Beams, and 999 energy.</summary>
    private static BossFight BotwoonFight { get; } = new("rooms/maridia/botwoon.room", PixelPosition.FromWhole(192, 187), (96, 21),
        samus =>
        {
            foreach (string equipment in new[] { Equipment.XrayScope, Equipment.ChargeBeam, Equipment.PlasmaBeam })
                samus.Inventory.Grant(equipment);
            Fill(samus, Amounts.Energy, 999);
        },
        room => room.Enemies.OfType<Botwoon>().Single());

    /// <summary>Draygon's room: Samus at 256,443 with the Gravity Suit, the X-ray Scope, the Charge and Plasma Beams, and 999 energy.</summary>
    private static BossFight DraygonFight { get; } = new("rooms/maridia/draygon.room", PixelPosition.FromWhole(256, 443), (160, 277),
        samus =>
        {
            foreach (string equipment in new[] { Equipment.GravitySuit, Equipment.XrayScope, Equipment.ChargeBeam, Equipment.PlasmaBeam })
                samus.Inventory.Grant(equipment);
            Fill(samus, Amounts.Energy, 999);
        },
        room => room.Enemies.OfType<Draygon>().Single());

    /// <summary>The Metal Pirates' room: Samus at 328,187 with the Varia Suit, the X-ray Scope, the Plasma Beam and 999 energy; the first of its Pirates.</summary>
    private static BossFight SteelPirateFight { get; } = new("rooms/norfair/metal_pirates.room", PixelPosition.FromWhole(328, 187), (232, 21),
        samus =>
        {
            foreach (string equipment in new[] { Equipment.VariaSuit, Equipment.XrayScope, Equipment.PlasmaBeam })
                samus.Inventory.Grant(equipment);
            Fill(samus, Amounts.Energy, 999);
        },
        room => room.Enemies.Single(enemy => enemy.Name == "PirateGoldNinja"));

    /// <summary>Gives her <paramref name="amount"/> of <paramref name="name"/>, and as much to hold.</summary>
    private static void Fill(Samus samus, string name, int amount)
    {
        samus.Inventory.SetCapacity(name, amount);
        samus.Inventory.Fill(name);
    }

    /// <summary>
    /// The Phantoon fight of Classic's probes with Samus holding the Wave and Charge Beams and two Power Bombs, chosen,
    /// and the attack held from one of 21 updates from 1280 to 1680, so that the charge comes full and lets the Wave
    /// Beam's special attack loose into Phantoon in whatever state he is in then, his eye closed, open in its window or
    /// gone; held on, the charge comes full again and the second Power Bomb goes too. And with 100 missiles as well, the
    /// probes' missiles into his eye at 1565 and 1575 so that he swoops, the item switch to the Power Bombs at 1578, and
    /// the attack held from one of 31 updates from 1580 to 1700, so that the lights meet him in his swoop. The play
    /// matches the original CPU's on every update, his health among it, as <see cref="RunBossFights"/> says, with the
    /// lights out, where they are, and her Power Bombs. Classic's Wave attack against Phantoon (#418) was a slice of his
    /// collision with the lights set where he stood and his state written, his eye shut or open in his wait or his
    /// swoop; this is the same meeting in play, made on the original CPU, which reaches each of those
    /// (<c>wave-phantoon-418.zip</c>, 52 cases).
    /// </summary>
    [Check]
    public void WaveAttacksIntoPhantoonMatchTheCartridge() =>
        RunBossFights("wave-phantoon-play-418.csv", 52, PhantoonFight, (key, samus, phantoon) =>
        {
            Fill(samus, Amounts.Missiles, key[0] == 1 ? 100 : 0);
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(Equipment.WaveBeam);
            Fill(samus, Amounts.PowerBombs, 2);
        }, "wave-phantoon-418.zip");

    /// <summary>Plays each case of one of Classic's Phantoon captures (in <c>phantoon.zip</c>) as <see cref="RunBossFights"/> does.</summary>
    private static void RunPhantoonFights(string entry, int cases, Action<int[], Samus, Enemy>? setUp = null) =>
        RunBossFights(entry, cases, PhantoonFight, setUp, "phantoon.zip");

    /// <summary>
    /// Plays each case of one of Classic's boss captures (in <paramref name="zip"/>), keyed by its columns before the
    /// update's: the boss's room from its start as the probe set it up (<paramref name="fight"/>, then
    /// <paramref name="setUp"/>), the random number at $61, and the input the probe recorded on each update. Her place,
    /// and her energy where the capture has it; the boss's place and health; and, where the capture has them, the places
    /// of what the enemies launch and leave, the lights of her special attack out, where they are, in no order, and her
    /// Power Bombs: all match the original CPU's on every update.
    /// </summary>
    private static void RunBossFights(string entry, int cases, BossFight fight, Action<int[], Samus, Enemy>? setUp = null, string zip = "boss-x-plasma-402.zip")
    {
        string[] lines = Lines(zip, entry);
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        int frameColumn = Column("frame");
        int[] keys = [.. Enumerable.Range(0, frameColumn)];
        bool energyRecorded = header.Contains("samusHealth"), placesRecorded = header.Contains("p0_id");
        bool lightsRecorded = header.Contains("lights"), powerBombsRecorded = header.Contains("powerBombs");
        bool lightPlacesRecorded = header.Contains("lightsAt");
        (int Id, int X, int Y)[] placeColumns = placesRecorded
            ? [.. Enumerable.Range(0, 18).Select(place => (Column($"p{place}_id"), Column($"p{place}_x"), Column($"p{place}_y")))]
            : [];
        (int healthColumn, int xColumn, int yColumn, int samusXColumn, int samusYColumn) =
            (Column("health"), Column("x"), Column("y"), Column("samusX"), Column("samusY"));
        // The probe wrote its input word in decimal, where the captures' readers take it in hexadecimal.
        int inputColumn = Column("input");
        var groups = lines.Skip(1).Select(line => line.Split(','))
            .Select(fields => { fields[inputColumn] = int.Parse(fields[inputColumn], System.Globalization.CultureInfo.InvariantCulture).ToString("X4"); return fields; })
            .GroupBy(fields => string.Join(",", keys.Select(column => fields[column]))).ToList();
        Expect.Equal(cases, groups.Count);
        foreach (var group in groups)
        {
            var recorded = new CaptureCase(header, [.. group]);
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            using var play = new GlitchPlay(fight.Room, fight.At, Facing.Right, viewAt: fight.View);
            Samus samus = play.Samus;
            fight.Equip(samus);
            // A boss sleeps until its room's encounter finds Samus in the fight's region, which it does on the play's
            // first update, after the enemies' turns; a door's passage does it before play. The probe's boss was awake
            // from its first row, so that update is played first wherever the boss sleeps.
            Enemy boss = fight.Boss(play.Room);
            if (boss.IsAsleep)
                play.Step();
            Expect.False(boss.IsAsleep, $"{entry}: the boss is awake as the probe's first row is played");
            play.Session.Random.Restart(0x61);
            setUp?.Invoke(key, samus, boss);
            foreach (string[] fields in recorded.Rows)
            {
                int frame = int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture);
                play.Step(recorded.Held(frame));
                // The cartridge's enemy projectile places hold what the enemies launch, the drops they leave and a
                // drop's empty pause: the game's places of what the enemies launch and leave.
                string held = placesRecorded
                    ? string.Join(" ", play.Room.PlaceHolders.Select(PlaceHolderAt).Select(at => (X: at.X.Whole & 0xffff, Y: at.Y.Whole & 0xffff)).Order())
                    : "";
                string recordedHeld = string.Join(" ", placeColumns.Where(column => fields[column.Id] != "0")
                    .Select(column => (X: int.Parse(fields[column.X]), Y: int.Parse(fields[column.Y]))).Order());
                // Places are written as the cartridge writes its words: one left of the room is a word near 65536.
                string actual = $"{samus.Position.X.Whole & 0xffff},{samus.Position.Y.Whole & 0xffff}," +
                    $"{(energyRecorded ? samus.Inventory.Amount(Amounts.Energy) : "")}," +
                    $"{boss.Position.X.Whole & 0xffff},{boss.Position.Y.Whole & 0xffff},{boss.Health.Current},[{held}]," +
                    $"{(lightsRecorded ? play.Room.Projectiles.Count(projectile => projectile is SpecialAttack && !play.Room.IsLeaving(projectile)) : "")}," +
                    $"{(powerBombsRecorded ? samus.Inventory.Amount(Amounts.PowerBombs) : "")}," +
                    (lightPlacesRecorded ? string.Join(" ", play.Room.Projectiles.Where(projectile => projectile is SpecialAttack && !play.Room.IsLeaving(projectile))
                        .Select(light => $"{light.Position.X.Whole & 0xffff}:{light.Position.Y.Whole & 0xffff}").Order(StringComparer.Ordinal)) : "");
                string expected = $"{fields[samusXColumn]},{fields[samusYColumn]},{(energyRecorded ? fields[Column("samusHealth")] : "")}," +
                    $"{fields[xColumn]},{fields[yColumn]},{fields[healthColumn]},[{recordedHeld}]," +
                    $"{(lightsRecorded ? fields[Column("lights")] : "")},{(powerBombsRecorded ? fields[Column("powerBombs")] : "")}," +
                    (lightPlacesRecorded ? string.Join(" ", fields[Column("lightsAt")].Split('/').Where(light => light != "0").Order(StringComparer.Ordinal)) : "");
                if (actual != expected)
                {
                    throw new CheckFailedException($"{zip} {entry} case {group.Key} frame {frame}: samusX,samusY,samusHealth,x,y,health,[places],lights,powerBombs,lightsAt " +
                        $"expected {expected}, got {actual}, Samus in {samus.State.GetType().Name}.");
                }
            }
        }
    }

    /// <summary>Where something holding one of the places of what the enemies launch and leave is.</summary>
    private static PixelPosition PlaceHolderAt(IRoomEntity holder) => holder switch
    {
        Projectile projectile => projectile.Position,
        Pickup pickup => pickup.Position,
        Effect effect => effect.Position,
        _ => throw new CheckFailedException($"A {holder.GetType().Name} holds one of the room's places, which the check does not place."),
    };
}
