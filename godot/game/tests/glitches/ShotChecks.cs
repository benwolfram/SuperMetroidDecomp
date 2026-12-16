using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Data;
using Godot;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// Shots as the cartridge carries them, glitches included: Classic's technique verifications, each against the
/// original CPU's records its fixture keeps.
/// </summary>
public sealed class ShotChecks
{
    /// <summary>
    /// The ten-missile Zebetite kill (https://wiki.supermetroid.run/10_Missile_Zebetite_Kill): a Zebetite mends a
    /// little on each turn it takes, but none for 5 after a hit, and takes turns only while the
    /// view reaches it, so ten missiles fell it only if it is kept out of view most of the time between them. In Mother
    /// Brain's room, with one Zebetite fallen (the pair at 632 standing) or three (the last pair, at 248), ten missiles
    /// of 100 strike it 20 updates apart from update 0, before the enemies' turn of their update, and the view lies over
    /// it for the first 1 to 6 of each 20 updates, or all of them, and off it just past its right edge otherwise, and
    /// over it from update 200: whether it stands, its health and how many have fallen match the original CPU's every
    /// update of 212: Classic's ten-missile Zebetite kill (#443, its capture <c>zebetite-ten-native.csv</c> in
    /// <c>zebetite-443.zip</c>, 14 cases). Out of view for all but 5 of each 20 updates or more, it falls on update 200
    /// at the earliest; out of view for 14 or fewer, or never, it stands with 10 or 150 health left.
    /// </summary>
    [Check]
    public void ZebetitesFallToTenMissilesAsOnTheCartridge()
    {
        string[] lines = Lines("zebetite-443.zip", "zebetite-ten-native.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int generationColumn, int visibleColumn, int frameColumn, int idColumn, int healthColumn, int eventsColumn) =
            (Column("generation"), Column("visible"), Column("frame"), Column("id"), Column("health"), Column("events"));
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Generation: int.Parse(cells[generationColumn]), Visible: int.Parse(cells[visibleColumn]))).ToList();
        Expect.Equal(14, cases.Count);
        foreach (var group in cases)
        {
            (int generation, int visible) = group.Key;
            string label = $"generation {generation}, in view {visible}";
            using var play = new GlitchPlay("rooms/tourian/mother_brain.room", PixelPosition.FromWhole(984, 136), Facing.Left);
            for (int fallen = 0; fallen < generation; fallen++)
                play.Session.Progress.Record($"zebetite_destroyed_{fallen}");
            play.Restart(PixelPosition.FromWhole(984, 136), Facing.Left);
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Energy, 1499);
            samus.Inventory.Fill(Amounts.Energy);
            var zebetite = play.Room.GetNode<Game.Enemies.Zebetite>("Zebetite");
            Collider hurtbox = zebetite.GetNode<Collider>("Hurtbox");
            int over = zebetite.Position.X.Whole - 128, past = zebetite.Position.X.Whole + zebetite.BodyHalfWidth + 1;
            int Fallen() => Enumerable.Range(0, 4).Count(at => play.Session.Progress.Has($"zebetite_destroyed_{at}"));
            foreach (string[] row in group.OrderBy(cells => int.Parse(cells[frameColumn])))
            {
                int frame = int.Parse(row[frameColumn]);
                if (frame < 200 && frame % 20 == 0)
                    zebetite.TakeHit(new Hit(100, HitSide.Player, new HitKind(HitKinds.Missile)), hurtbox);
                play.Session.Camera.MoveTo(frame >= 200 || frame % 20 < visible ? over : past, 0);
                play.Step();

                bool stands = row[idColumn] != "0";
                string at = $"{label} update {frame}";
                Expect.Equal(stands, !zebetite.IsDead, $"{at}: whether a Zebetite stands");
                if (stands)
                    Expect.Equal(int.Parse(row[healthColumn]), zebetite.Health.Current, $"{at}: its health");
                Expect.Equal(int.Parse(row[eventsColumn]) >> 3, Fallen(), $"{at}: how many have fallen");
            }
        }
    }

    /// <summary>
    /// The Zebetite double kill (https://wiki.supermetroid.run/10_Missile_Zebetite_Kill, "any projectile", "including
    /// a beam shot"): a lethal missile into the lower stub of a pair empties both, the upper falls on its
    /// turn and the next Zebetite stands in its place, while the emptied lower stub lies a few updates more; a shot
    /// striking that stub then hands its empty health to the new Zebetite, which falls too. In Mother Brain's room
    /// with one Zebetite fallen, the pair at 632 standing at 100 health, a missile of 100 strikes the lower stub, and
    /// a beam shot of 20 strikes it again before the enemies' turn of update 0 to 8, while it lies; the view lies over
    /// the pair, and from update 8 over the Zebetite standing then: whether each stub
    /// stands, the upper's health and how many have fallen match the original CPU's every update of 12: Classic's
    /// Zebetite double kill (#443, its capture <c>zebetite-double-native.csv</c> in <c>zebetite-443.zip</c>, 9 cases).
    /// The probe made both stubs before its first update; the check plays an update first, on which the pair makes its
    /// lower stub, and sets both to 100 after it.
    /// </summary>
    [Check]
    public void ZebetitesFallTwiceToAShotIntoAnEmptiedStubAsOnTheCartridge()
    {
        string[] lines = Lines("zebetite-443.zip", "zebetite-double-native.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int delayColumn, int frameColumn, int healthColumn, int lowerColumn, int eventsColumn) =
            (Column("delay"), Column("frame"), Column("health"), Column("secondaryId"), Column("events"));
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => int.Parse(cells[delayColumn])).ToList();
        Expect.Equal(9, cases.Count);
        foreach (var group in cases)
        {
            int delay = group.Key;
            string label = $"the second shot on update {delay}";
            using var play = new GlitchPlay("rooms/tourian/mother_brain.room", PixelPosition.FromWhole(984, 136), Facing.Left);
            play.Session.Progress.Record("zebetite_destroyed_0");
            play.Restart(PixelPosition.FromWhole(984, 136), Facing.Left);
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Energy, 1499);
            samus.Inventory.Fill(Amounts.Energy);
            var upper = play.Room.GetNode<Game.Enemies.Zebetite>("Zebetite");
            int over = upper.Position.X.Whole - 128;
            play.Session.Camera.MoveTo(over, 0);
            play.Step();
            Game.Enemies.Zebetite lower = play.Room.GetChildren().OfType<Game.Enemies.Zebetite>().SingleOrDefault(stub => stub != upper)
                ?? throw new CheckFailedException("The pair made no lower stub on its first turn.");
            foreach (Game.Enemies.Zebetite stub in (Game.Enemies.Zebetite[])[upper, lower])
                stub.Health.Take(stub.Health.Current - 100);
            Collider lowerHurtbox = lower.GetNode<Collider>("Hurtbox");
            lower.TakeHit(new Hit(100, HitSide.Player, new HitKind(HitKinds.Missile)), lowerHurtbox);
            int Fallen() => Enumerable.Range(0, 4).Count(at => play.Session.Progress.Has($"zebetite_destroyed_{at}"));
            foreach (string[] row in group.OrderBy(cells => int.Parse(cells[frameColumn])))
            {
                int frame = int.Parse(row[frameColumn]);
                bool lowerStands = !lower.IsDead && GodotObject.IsInstanceValid(lower);
                if (frame == delay && lowerStands)
                    lower.TakeHit(new Hit(20, HitSide.Player, new HitKind(HitKinds.Beam)), lowerHurtbox);
                // From update 8 the view is put over the Zebetite standing then, as the probe put it.
                if (frame == 8)
                    over = upper.Position.X.Whole - 128;
                play.Session.Camera.MoveTo(over, 0);
                play.Step();

                string at = $"{label}, update {frame}";
                Expect.Equal(row[lowerColumn] != "0", !lower.IsDead && GodotObject.IsInstanceValid(lower), $"{at}: whether the lower stub stands");
                Expect.Equal(int.Parse(row[healthColumn]), upper.Health.Current, $"{at}: the Zebetite's health");
                Expect.Equal(int.Parse(row[eventsColumn]) >> 3, Fallen(), $"{at}: how many have fallen");
            }
        }
    }

    /// <summary>
    /// The Ice Zebetite skip (https://wiki.supermetroid.run/14%25#Techniques, https://wiki.supermetroid.run/Mother_Brain_Room):
    /// in Mother Brain's room with no Zebetite fallen, Samus, with the Morph Ball, the Gravity Suit, the Ice Beam and
    /// 399 energy, starts falling from rest at (900, 100) facing left, the view at (768, 0), walks left for 60 updates
    /// and aims up and shoots to update 299, freezing the lower Rinka at (823, 166), and then plays the run Classic
    /// transcribed frame by frame from the low-percent reference video, to update 599, by which she is past the first
    /// Zebetite with its health whole. Her place, her energy and the Zebetite's health match the original CPU's every
    /// update: Classic's Ice Zebetite skip (#442). Classic's capture began from private exports of the room after its
    /// set-up; its probe made again (<c>zebetite-ice-skip-442.zip</c>) plays the whole room from its loading, its PLMs
    /// and enemies with it, the view in place before the enemies load as a door's entry puts it, the random number the
    /// probes' 0x61. From there Classic's own timing (the run from update 120) does not pass: a Rinka forms again at the
    /// frozen one's place and strikes her, on the cartridge as here; the run from update 300 does.
    /// </summary>
    [Check]
    public void TheIceZebetiteSkipPassesAsOnTheCartridge()
    {
        string[] lines = Lines("zebetite-ice-skip-442.zip", "zebetite-ice-skip-442.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn, int energyColumn, int zebetiteColumn) = (Column("frame"), Column("x"), Column("y"), Column("health"), Column("zebetite"));
        var recorded = new CaptureCase(header, [.. lines.Skip(1).Select(line => line.Split(','))]);
        using var play = new GlitchPlay("rooms/tourian/mother_brain.room", PixelPosition.FromWhole(900, 100), Facing.Left, viewAt: (768, 0));
        // The room is entered again with the probe's random number, 0x61, as its loading began with it: its turrets
        // draw their first waits as it is set up.
        play.Session.Random.Restart(0x61);
        play.Restart(PixelPosition.FromWhole(900, 100), Facing.Left, viewAt: (768, 0));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.GravitySuit);
        samus.Inventory.Grant(Equipment.IceBeam);
        samus.Inventory.SetCapacity(Amounts.Energy, 399);
        samus.Inventory.Fill(Amounts.Energy);
        samus.ChangeState(new FallingState());
        samus.Position = PixelPosition.FromWhole(900, 100);
        samus.Velocity = PixelVelocity.Zero;
        samus.FallFromRest();
        var zebetite = play.Room.GetNode<Game.Enemies.Zebetite>("Zebetite");
        string Place(Pixels pixels) => $"{Hex(pixels.Whole)}{Hex(pixels.Fraction)}";
        var lately = new Queue<string>();
        foreach (string[] row in recorded.Rows)
        {
            int frame = int.Parse(row[frameColumn]);
            play.Step(recorded.Held(frame));
            string actual = $"{Place(samus.Position.X)},{Place(samus.Position.Y)},{samus.Inventory.Amount(Amounts.Energy)},{zebetite.Health.Current}";
            string expected = $"{row[xColumn]},{row[yColumn]},{row[energyColumn]},{row[zebetiteColumn]}";
            lately.Enqueue($"{frame}: {actual} {samus.State.GetType().Name}");
            if (lately.Count > 5)
                lately.Dequeue();
            if (actual != expected)
                throw new CheckFailedException($"update {frame}: x,y,energy,zebetite expected {expected}, got {actual}. The game's last updates: {string.Join("; ", lately)}.");
        }

        Expect.True(samus.Position.X.Whole < zebetite.Position.X.Whole, "she is past the first Zebetite");
    }

    /// <summary>
    /// Low-ammo Metroid Power Bomb farming: a Metroid takes 100 from each Power Bomb blast that meets it, so with one
    /// pack of five Power Bombs three blasts kill it, and what it drops is the random number's choice, a Power Bomb
    /// among them, which refills the pack. Samus is the morph ball on a floor at (128, 249) facing right, with the Morph
    /// Ball, the Gravity Suit, 399 energy, five Power Bombs (chosen), ten Missiles and ten Super Missiles, a Metroid of
    /// 500 at (128, 201), 40 above her, which flies down to her; the random number is one of 1 to 4; she lays a Power Bomb on update 5 and 350, and 695 in the
    /// three-bomb cases; Up on 850 and the jump on 855 to 884 reach the drop. Her place, her energy, her Power Bombs,
    /// the Metroid's health and the room's kills match the original CPU's every update of 1,050: Classic's Metroid
    /// Power Bomb farming (#441). Classic's capture began from a private export of its flat-floor fixture; its probe
    /// made again (<c>metroid-farming-441.zip</c>, 8 cases) is a room 32 blocks by 32 with a floor along row 16 and the
    /// Metroid from a population entry of its own. The blasts meet it on 96, 144, 441, 489 and 786; the fifth kills it,
    /// and with the random number at 1 it leaves a Power Bomb, at 2 to 4 energy.
    /// </summary>
    [Check(SplitsCases = true)]
    public void MetroidPowerBombFarmingMatchesTheCartridge()
    {
        Enemy? metroid = null;
        GlitchRoom room = GlitchRoom.Open("metroid_farming", 32, 32, (_, row) => row == 16) with
        {
            // The Metroid stands in the room as it is entered, so that it takes its turns from the first update.
            Furnishing = () =>
            {
                metroid = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/metroid/metroid.tscn").Instantiate<Enemy>();
                metroid.Position = PixelPosition.FromWhole(128, 201);
                return [metroid];
            },
        };
        Enemy Metroid() => metroid ?? throw new CheckFailedException("The Metroid was not made.");
        RunPositionMatrix("metroid-farming-441.zip", "metroid-farming-441.csv", 8, ["seed", "shots"], new CaptureRun(), (key, recorded) =>
            (room, PixelPosition.FromWhole(128, 249), false, (play, samus) =>
            {
                samus.Inventory.Grant(Equipment.MorphBall);
                samus.Inventory.Grant(Equipment.GravitySuit);
                foreach ((string amount, int most) in (ReadOnlySpan<(string, int)>)[(Amounts.Energy, 399), (Amounts.PowerBombs, 5), (Amounts.Missiles, 10), (Amounts.SuperMissiles, 10)])
                {
                    samus.Inventory.SetCapacity(amount, most);
                    samus.Inventory.Fill(amount);
                }

                samus.ChangeState(new CrawlingState());
                samus.Position = PixelPosition.FromWhole(128, 249);
                samus.Velocity = PixelVelocity.Zero;
                samus.Select(Amounts.PowerBombs);
                play.Session.Random.Restart((ushort)key[0]);
            }, (play, frame) => recorded.Held(frame)),
            ("health", samus => $"{samus.Inventory.Amount(Amounts.Energy)}"),
            ("powerBombs", samus => $"{samus.Inventory.Amount(Amounts.PowerBombs)}"),
            ("metroid", _ => $"{(Metroid().IsDead ? 0 : Metroid().Health.Current)}"),
            ("killed", samus => $"{samus.Room.EnemiesKilled}"));
    }

    /// <summary>Classic's fixtures of the original CPU's records, from the repository's root.</summary>
    private static string Fixture(string name) =>
        Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "csharp", "test-fixtures", "movement-release", name);

    /// <summary>
    /// A beam fired along a corridor of Landing Site lives only while the view keeps it in sight: standing, the view
    /// stays and the shot goes out of sight and ends before the wall at the corridor's end; walking after it, the view
    /// follows her and keeps the shot in sight until it strikes the wall. Samus, the view and the shot match the
    /// original CPU's every update: Classic's camera-following Hero shots (#411, <c>--hero-shot-runtime</c>,
    /// <c>hero-runtime-603.csv</c>). The corridor is Classic's, cut into a room the size of Landing Site with its
    /// screens; the cartridge's pose numbers and the shot's type word and instruction have no counterpart here. The
    /// shot's place, to its part of a pixel, is compared on every update, which its motion shows exactly: the speed it
    /// keeps is the one it moved by on the cartridge, and the one it will move by here, an update apart.
    /// </summary>
    [Check]
    public void AHeroShotLivesWhileTheViewFollowingHerKeepsItInSight()
    {
        // walking,frame,samusX,samusSubX,samusY,samusSubY,(pose),cameraX,cameraY,shotX,shotSubX,shotY,shotSubY,vx,vy,type,(instruction)
        var native = File.ReadLines(Fixture("hero-runtime-603.csv")).Skip(1).Select(line => line.Split(','))
            .ToDictionary(fields => (fields[0] == "1", int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture)), fields => fields);
        GlitchRoom corridor = GlitchRoom.Open("hero_corridor", 144, 80,
            (column, row) => column is >= 16 and < 64 && row is >= 16 and < 36 && (row >= 32 || column == 54)) with
        {
            PlayerInView = new Vector2I(96, 160),
            ViewAboveWhileRising = 160,
            ViewAboveOtherwise = 112,
            Screens =
            [
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                2, 0, 1, 1, 1, 1, 1, 1, 1,
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                2, 2, 2, 2, 2, 2, 2, 2, 2,
            ],
        };

        foreach (bool walking in new[] { false, true })
        {
            using var play = new GlitchPlay(corridor, PixelPosition.FromWhole(512, 490), Facing.Right, (400, 350));
            Samus samus = play.Samus;
            Projectile? shot = null;
            Effect? explosion = null;
            string Record(int frame)
            {
                PixelPosition at = samus.Position;
                string state = string.Join(",", Hex(at.X.Whole), Hex(at.X.Fraction), Hex(at.Y.Whole), Hex(at.Y.Fraction),
                    Hex(play.Session.Camera.Left), Hex(play.Session.Camera.Top));
                if (explosion is not null)
                    return $"{frame}: {state}, explosion {Hex(explosion.Position.X.Whole)},{Hex(explosion.Position.Y.Whole)}";
                if (shot is null || play.Room.IsLeaving(shot) || !play.Room.Projectiles.Contains(shot))
                    return $"{frame}: {state}, no shot";
                return $"{frame}: {state}, shot {string.Join(",", Hex(shot.Position.X.Whole), Hex(shot.Position.X.Fraction), Hex(shot.Position.Y.Whole), Hex(shot.Position.Y.Fraction))}";
            }

            string Expected(int frame)
            {
                string[] fields = native[(walking, frame)];
                string state = string.Join(",", fields[2], fields[3], fields[4], fields[5], fields[7], fields[8]);
                // The cartridge's shot becomes its explosion in its own slot (type $8700); the game's leaves one.
                return fields[15] switch
                {
                    "0000" => $"{frame}: {state}, no shot",
                    "8700" => $"{frame}: {state}, explosion {fields[9]},{fields[11]}",
                    _ => $"{frame}: {state}, shot {string.Join(",", fields[9], fields[10], fields[11], fields[12])}",
                };
            }

            var compared = new List<(string Expected, string Actual)>();
            for (int frame = -64; frame < 0; frame++)
            {
                play.Step();
                compared.Add((Expected(frame), Record(frame)));
            }

            for (int frame = 0; native.ContainsKey((walking, frame)); frame++)
            {
                var before = play.Room.GetChildren().OfType<Effect>().ToHashSet();
                play.Step(frame == 0 ? [GameAction.Attack] : walking ? [GameAction.Right] : []);
                shot ??= play.Room.Projectiles.FirstOrDefault(projectile => projectile.Side == HitSide.Player);
                bool shotGone = shot is not null && (play.Room.IsLeaving(shot) || !play.Room.Projectiles.Contains(shot));
                if (shotGone)
                    explosion = play.Room.GetChildren().OfType<Effect>().FirstOrDefault(effect => !before.Contains(effect));
                compared.Add((Expected(frame), Record(frame)));
            }

            (string expected, string actual) = compared.FirstOrDefault(pair => pair.Expected != pair.Actual);
            if (expected is not null)
                throw new CheckFailedException($"walking {walking}: expected {expected}, got {actual}.");
        }
    }

    /// <summary>
    /// A shot fired diagonally down from beside a room's side edge, of the Power Beam, the Wave Beam, or the Wave Beam
    /// with the Spazer: the shot's place matches the original CPU's every update of 40, and the shot blocks it breaks.
    /// The Wave beam's span reads the room's blocks in their reading order, so past the room's right edge it reaches the
    /// next row's first blocks, and left of the left edge the last column, rows below: it breaks shot blocks along the
    /// far side of the room that its place never comes near: Classic's side wrap-around shots (#409, its native capture
    /// <c>wrap-shot-409.zip</c>, 6 cases). The room is the probe's, 64 blocks by 128, a solid column along the side
    /// she fires from and a column of shot blocks along the other; she stands at 992 aiming down to the right, or at 32
    /// aiming down to the left, at a height of 128, and fires on the first update.
    /// </summary>
    [Check]
    public void WrapAroundShotsMatchTheCartridge()
    {
        string[] lines = Lines("wrap-shot-409.zip", "wrap-shot-409.csv");
        string[] header = lines[0].Split(',');
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Left: cells[0] == "1", Beam: int.Parse(cells[1]))).ToList();
        Expect.Equal(6, cases.Count);
        using var assets = new GlitchAssets();
        foreach (var group in cases)
        {
            (bool left, int beam) = group.Key;
            int targets = left ? 63 : 0;
            PixelPosition stood = PixelPosition.FromWhole(left ? 32 : 992, 128);
            GlitchRoom room = WrapRoom($"wrap_shot_{(left ? "left" : "right")}", 64, 128, left, stood,
                (column, _) => column == targets ? 'S' : null) with
            {
                Tiles = new Dictionary<char, Dictionary<string, object>>
                {
                    ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_respawning_break1x1.json" },
                    ['f'] = StandingFloor(stood).Tile,
                },
            };

            // The shot blocks broken, as the capture lists the level words changed: each one's place in the room's
            // reading order and the air with the broken block's picture the cartridge writes there.
            PlayWrapShot(room, stood, left, beam == 0 ? [] : beam == 1 ? [Equipment.WaveBeam] : [Equipment.WaveBeam, Equipment.Spazer],
                header, [.. group], $"case {(left ? 1 : 0)},{beam}", assets, ("changed", word => word, play => string.Concat(Enumerable.Range(0, 128)
                    .Where(row => !play.Room.Terrain.IsSolidIn(new PixelRect(targets * 16, row * 16, 16, 16), SlopeTreatment.Ignore))
                    .Select(row => $"{Hex(row * 64 + targets)}:0052;"))));
        }
    }

    /// <summary>
    /// A shot fired diagonally down from beside the side edge of a room as wide and tall as the Landing Site, Crocomire's
    /// room or Green Brinstar's main shaft, from where Classic found a blue door's cap on the far side of the room within
    /// reach of the Wave scan's wrap, and a pixel either side: of the Power Beam, the Wave Beam, or the Wave Beam with
    /// the Plasma Beam (the Spazer in the shaft). The shot's place matches the original CPU's every update of 40, and
    /// whether the cap is open: the wider strip opens it on update 9 from the first two places and the one left of them,
    /// the plain Wave Beam's on update 5 in the shaft, and nothing else opens it: Classic's wrap-around shot widths (#409,
    /// its native capture <c>wrap-width-409.zip</c>, 27 cases). Each room is the probe's: a solid column along the side
    /// she fires from, and the cap, four blocks tall, at the place the probe found it.
    /// </summary>
    [Check]
    public void WrapAroundShotsOpenDoorsAsOnTheCartridge()
    {
        string[] lines = Lines("wrap-width-409.zip", "wrap-width-409.csv");
        string[] header = lines[0].Split(',');
        int[] widths = [144, 128, 64], heights = [80, 16, 192], originsX = [2260, 2004, 38], originsY = [546, 34, 1606], targets = [0x1561, 0x301, 0x2981];
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Room: int.Parse(cells[0]), Beam: int.Parse(cells[1]), Offset: int.Parse(cells[2]))).ToList();
        Expect.Equal(27, cases.Count);
        using var assets = new GlitchAssets();
        foreach (var group in cases)
        {
            (int index, int beam, int offset) = group.Key;
            bool left = index == 2;
            (int width, int target) = (widths[index], targets[index]);
            PixelPosition stood = PixelPosition.FromWhole(originsX[index] + offset, originsY[index]);
            GlitchRoom room = WrapRoom($"wrap_width_{index}_{offset}", width, heights[index], left, stood, (_, _) => null) with
            {
                Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = StandingFloor(stood).Tile },
                Furnishing = () =>
                {
                    var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn").Instantiate<Barrier>();
                    cap.Name = "Cap";
                    cap.Set("DataFile", "objects/door_cap_blue_right.json");
                    cap.Position = PixelPosition.FromWhole(target % width * 16, target / width * 16);
                    return [cap];
                },
            };
            string[] beams = beam == 0 ? [] : beam == 1 ? [Equipment.WaveBeam] : [Equipment.WaveBeam, left ? Equipment.Spazer : Equipment.PlasmaBeam];
            PlayWrapShot(room, stood, left, beams, header, [.. group], $"case {index},{beam},{offset}", assets,
                ("target", word => word == "840C" ? "open" : "shut", play => play.Room.Objects.OfType<Barrier>().Single().IsOpen ? "open" : "shut"));
        }
    }

    /// <summary>
    /// A room <paramref name="width"/> blocks by <paramref name="height"/> with a solid column along the side a shot is
    /// fired from (its left with <paramref name="left"/>), a floor at her feet where she stands
    /// (<see cref="Captures.StandingFloor"/>, written "f"), and the tiles <paramref name="tile"/> gives elsewhere.
    /// </summary>
    private static GlitchRoom WrapRoom(string name, int width, int height, bool left, PixelPosition stood, Func<int, int, char?> tile)
    {
        int solid = left ? 0 : width - 1;
        Func<int, int, char?> floor = StandingFloor(stood).Places;
        return new GlitchRoom(name, [.. Enumerable.Range(0, height).Select(row => string.Concat(Enumerable.Range(0, width).Select(column =>
            column == solid ? '#' : tile(column, row) ?? floor(column, row) ?? '.')))]);
    }

    /// <summary>
    /// Plays a shot fired diagonally down from where the probe stood her, in <paramref name="room"/>, with
    /// <paramref name="beams"/> on, comparing the shot's place on every update with the capture's rows, and the column
    /// <paramref name="also"/> names as its reading of the recorded word and the play's answer say. The probe moved her
    /// not at all; the game's play stands her where the probe stood her, through a lead-in past the arrival, in which no
    /// shot is fired, and as she fires on the first update.
    /// </summary>
    private static void PlayWrapShot(GlitchRoom room, PixelPosition stood, bool left, string[] beams, string[] header, string[][] rows,
        string label, GlitchAssets assets, (string Column, Func<string, string> Read, Func<GlitchPlay, string> Actual) also)
    {
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int subXColumn, int yColumn, int subYColumn, int typeColumn, int alsoColumn) =
            (Column("frame"), Column("x"), Column("subx"), Column("y"), Column("suby"), Column("type"), Column(also.Column));
        using var play = new GlitchPlay(room, stood, left ? Facing.Left : Facing.Right, assets: assets);
        Samus samus = play.Samus;
        foreach (string beam in beams)
            samus.Inventory.Grant(beam);
        void Stand()
        {
            samus.ChangeState(new StandingState());
            samus.Aim = Aim.DiagonalDown;
            samus.Position = stood;
            samus.Velocity = PixelVelocity.Zero;
        }

        for (int update = 0; update < 64; update++)
        {
            Stand();
            play.Step();
        }

        foreach (string[] fields in rows)
        {
            int frame = int.Parse(fields[frameColumn]);
            if (frame == 0)
                Stand();
            play.Step(frame == 0 ? [GameAction.Attack] : []);
            string at = $"{label} frame {frame}";
            Projectile? shot = play.Room.Projectiles.FirstOrDefault(projectile => projectile.Side == HitSide.Player);
            // The cartridge's shot becomes its explosion in its own slot (type $8700); the game's shot ends.
            bool live = fields[typeColumn] is not ("0000" or "8700");
            Expect.Equal(live, shot is not null, $"{at}: whether the shot is there");
            if (shot is not null)
            {
                Expect.Equal($"{fields[xColumn]}{fields[subXColumn]},{fields[yColumn]}{fields[subYColumn]}",
                    $"{Hex(shot.Position.X.Whole)}{Hex(shot.Position.X.Fraction)},{Hex(shot.Position.Y.Whole)}{Hex(shot.Position.Y.Fraction)}",
                    $"{at}: the shot's place");
            }

            Expect.Equal(also.Read(fields[alsoColumn]), also.Actual(play), $"{at}: {also.Column}");
        }
    }
}
