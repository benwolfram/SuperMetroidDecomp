using System.IO.Compression;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Classic's native captures of the original CPU, kept beside the glitch checks: where they are, how their lines are
/// read, how they write a word, and how their cases are played through the game.
/// </summary>
internal static class Captures
{
    /// <summary>The path of the capture archive named <paramref name="name"/>.</summary>
    public static string Fixture(string name) => ProjectSettings.GlobalizePath($"res://game_tests/glitches/fixtures/{name}");

    /// <summary>The lines of <paramref name="entry"/> in the archive <paramref name="zip"/>, its header first, empty lines left out.</summary>
    public static string[] Lines(string zip, string entry)
    {
        using ZipArchive archive = ZipFile.OpenRead(Fixture(zip));
        ZipArchiveEntry found = archive.GetEntry(entry) ?? throw new InvalidOperationException($"The capture {zip} holds no {entry}.");
        using var reader = new StreamReader(found.Open());
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>Lays one of her Power Bombs by hand at <paramref name="at"/>, as her own, whatever she is doing.</summary>
    internal static PowerBomb LayPowerBomb(Samus samus, PixelPosition at)
    {
        WeaponStats bomb = samus.Weapons.Named(Arsenal.PowerBomb);
        return samus.Weapons.Launch(samus, bomb, at, PixelVelocity.Zero, bomb.ShotsFor(samus.Inventory, charged: false)[0].Projectile) as PowerBomb
            ?? throw new CheckFailedException("Her Power Bomb is not a power bomb.");
    }

    /// <summary>
    /// How many updates after it is laid a Power Bomb's blast ends, offering a crystal flash as that update opens: the
    /// update it is gone on, laid away from her in <paramref name="room"/>.
    /// </summary>
    internal static int PowerBombLifetime(GlitchRoom room)
    {
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(200, 491), Facing.Right);
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        PowerBomb bomb = LayPowerBomb(play.Samus, PixelPosition.FromWhole(600, 491));
        for (int update = 0; update < 1000; update++)
        {
            play.Step();
            if (!play.Room.Projectiles.Contains(bomb))
                return update;
        }

        throw new CheckFailedException("A Power Bomb's blast did not end within 1,000 updates.");
    }

    /// <summary>A word as the captures write it.</summary>
    public static string Hex(int word) => (word & 0xFFFF).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// Plays each case of a native capture, <paramref name="cases"/> of them keyed by their first four columns, in
    /// the room, place, facing, setting and input <paramref name="setUp"/> gives, comparing her place across and down,
    /// to its parts of a pixel, with the capture's x and y columns on every update.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<Samus> Settle, Func<int, GameAction[]> Input)> setUp)
        => RunPositionMatrix(zip, entry, cases, 4, (key, recorded) =>
        {
            var (room, at, left, settle, input) = setUp(key, recorded);
            return (room, at, left, (play, samus) => settle(samus), (play, frame) => input(frame));
        });

    /// <summary>
    /// Plays each case of a native capture, <paramref name="cases"/> of them keyed by their first
    /// <paramref name="keyColumns"/> columns, in the room, place, facing, setting and input <paramref name="setUp"/>
    /// gives, these with the play itself, comparing her place across and down, to its parts of a pixel, with the
    /// capture's x and y columns on every update.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, int keyColumns,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp)
        => RunPositionMatrix(zip, entry, cases, header => [.. Enumerable.Range(0, keyColumns)], CaptureRun.Whole, setUp, []);

    /// <summary>
    /// Plays each case of a native capture, keyed by the columns <paramref name="keyColumns"/> names (in the order it
    /// names them), as <see cref="RunPositionMatrix(string, string, int, int, Func{int[], CaptureCase, ValueTuple{GlitchRoom, PixelPosition, bool, Action{GlitchPlay, Samus}, Func{GlitchPlay, int, GameAction[]}}?})"/> does.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, string[] keyColumns,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
        => RunPositionMatrix(zip, entry, cases, keyColumns, CaptureRun.Whole, setUp, also);

    /// <summary>
    /// Plays each case of a native capture as <see cref="RunPositionMatrix(string, string, int, string[], Func{int[], CaptureCase, ValueTuple{GlitchRoom, PixelPosition, bool, Action{GlitchPlay, Samus}, Func{GlitchPlay, int, GameAction[]}}?}, ValueTuple{string, Func{Samus, string}}[])"/>
    /// does, each case played as <paramref name="run"/> says.
    /// </summary>
    internal static void RunPositionMatrix(string zip, string entry, int cases, string[] keyColumns, CaptureRun run,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
        => RunPositionMatrix(zip, entry, cases, header => [.. keyColumns.Select(name => Array.IndexOf(header, name) is var column and >= 0
            ? column : throw new InvalidOperationException($"The capture {entry} has no column \"{name}\"."))], run, setUp, also);

    /// <param name="also">
    /// Further columns compared on every update with her place, each with what of her the check reads for it, written
    /// as the capture writes the column.
    /// </param>
    /// <param name="run">How each case is played, and how much of it.</param>
    internal static void RunPositionMatrix(string zip, string entry, int cases, Func<string[], int[]> keyColumnsOf, CaptureRun run,
        Func<int[], CaptureCase, (GlitchRoom Room, PixelPosition At, bool Left, Action<GlitchPlay, Samus> Settle, Func<GlitchPlay, int, GameAction[]> Input)?> setUp,
        params (string Column, Func<Samus, string> Actual)[] also)
    {
        string[] lines;
        using (ZipArchive archive = ZipFile.OpenRead(Fixture(zip)))
        using (var reader = new StreamReader(archive.GetEntry(entry)!.Open()))
            lines = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string[] header = lines[0].Split(',');
        int frameColumn = Array.IndexOf(header, "frame"), xColumn = Array.IndexOf(header, "x"), yColumn = Array.IndexOf(header, "y");
        int[] keyColumns = keyColumnsOf(header);
        int[] alsoColumns = [.. also.Select(column => Array.IndexOf(header, column.Column) is var index and >= 0
            ? index : throw new InvalidOperationException($"The capture {entry} has no column \"{column.Column}\"."))];
        var groups = lines[1..].Select(line => line.Split(',')).GroupBy(fields => string.Join(",", keyColumns.Select(column => fields[column]))).ToList();
        Expect.Equal(cases, groups.Count);
        using var assets = new GlitchAssets();
        using var restarted = new RestartedPlay(assets);
        // Run side by side, this process plays its share of the cases; cases restarted one after another in one play,
        // each in what the case before left, are played together by one process.
        bool wholeHere = run.Plays == CasePlay.Restarted && Engine.Tests.CheckShard.TakesWhole($"{zip}/{entry}");
        foreach ((var group, int caseIndex) in groups.Select((group, at) => (group, at)))
        {
            if (run.Plays == CasePlay.Restarted ? !wholeHere : !Engine.Tests.CheckShard.Takes(caseIndex))
                continue;
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            // A case the check leaves out, under a ticket of its own, is given no setting.
            var recorded = new CaptureCase(header, [.. group]);
            if (setUp(key, recorded) is not var (room, at, left, settle, input))
                continue;
            int? lastFrame = run.LastFrame?.Invoke(recorded);
            Facing facing = left ? Facing.Left : Facing.Right;
            using GlitchPlay? own = run.Plays == CasePlay.Fresh ? new GlitchPlay(room, at, facing, assets: assets) : null;
            GlitchPlay play = own ?? restarted.In(room, at, facing);
            Samus samus = play.Samus;
            settle(play, samus);
            string stateBefore = samus.State.GetType().Name;
            var lately = new Queue<string>();
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture);
                if (frame > lastFrame)
                    break;
                play.Step(input(play, frame));
                if (frame < run.FirstFrame)
                    continue;
                PixelPosition place = samus.Position;
                string Part(Pixels pixels) => run.Parts ? Hex(pixels.Fraction) : "";
                string Recorded(string word) => run.Parts ? word : word[..4];
                string actual = string.Join(",", [$"{Hex(place.X.Whole)}{Part(place.X)}", $"{Hex(place.Y.Whole)}{Part(place.Y)}", .. also.Select(column => column.Actual(samus))]);
                string expected = string.Join(",", [Recorded(fields[xColumn]), Recorded(fields[yColumn]),
                    .. also.Select((column, index) => run.Read(column.Column, fields[alsoColumns[index]]))]);
                string played = $"frame {frame}: {actual} in {samus.State.GetType().Name}, moving {samus.Velocity.X},{samus.Velocity.Y} {samus.Steering}{(samus.HasMomentum ? " with momentum" : "")}{(samus.IsRising ? " rising" : "")}{(samus.IsAdrift ? " adrift" : "")}";
                if (actual != expected)
                {
                    throw new CheckFailedException($"{zip} case {group.Key} frame {frame}: {string.Join(",", ["x", "y", .. also.Select(column => column.Column)])} expected {expected}, got {actual}, in {samus.State.GetType().Name} after {stateBefore}. " +
                        $"The game's last updates: {string.Join("; ", [.. lately, played])}.");
                }

                stateBefore = samus.State.GetType().Name;
                lately.Enqueue(played);
                if (lately.Count > 4)
                    lately.Dequeue();
            }
        }
    }

    /// <summary>One case of a native capture: its header and its rows, an update to a row.</summary>
    internal sealed record CaptureCase(string[] Header, IReadOnlyList<string[]> Rows)
    {
        /// <summary>
        /// What the probe's controller held on <paramref name="frame"/>, from its recorded input word, under the
        /// button setup every probe gave: B runs, A jumps, X shoots, Y cancels the item, Select selects one, R and L
        /// angle up and down, and Start pauses.
        /// </summary>
        public GameAction[] Held(int frame)
        {
            int frameColumn = Array.IndexOf(Header, "frame"), inputColumn = Array.IndexOf(Header, "input");
            string[] row = Rows.Single(fields => int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture) == frame);
            return ActionsHeld(row[inputColumn]);
        }
    }

    /// <summary>
    /// What a probe's controller held, from its recorded input word (<paramref name="input"/>, in hexadecimal), under
    /// the button setup every probe gave: B runs, A jumps, X shoots, Y cancels the item, Select selects one, R and L
    /// angle up and down, and Start pauses.
    /// </summary>
    public static GameAction[] ActionsHeld(string input)
    {
        int word = Convert.ToInt32(input, 16);
        (int Bit, GameAction Action)[] buttons =
        [
            (0x8000, Actions.Run), (0x4000, Actions.ItemCancel), (0x2000, Actions.ItemSelect), (0x1000, GameAction.Pause),
            (0x0800, GameAction.Up), (0x0400, GameAction.Down), (0x0200, GameAction.Left), (0x0100, GameAction.Right),
            (0x0080, GameAction.Jump), (0x0040, GameAction.Attack), (0x0020, Actions.AngleDown), (0x0010, Actions.AngleUp),
        ];
        int unknown = buttons.Aggregate(word, (rest, button) => rest & ~button.Bit);
        if (unknown != 0)
            throw new InvalidOperationException($"The input word {input} holds buttons {unknown:X4} no probe set up.");
        return [.. buttons.Where(button => (word & button.Bit) != 0).Select(button => button.Action)];
    }

    /// <summary>
    /// Plays a case of a native capture that pauses: the input the probe recorded on each update of play, and
    /// <paramref name="inThePause"/>'s on each update of the pause screen that plays none, comparing her place and the
    /// columns <paramref name="also"/> names with the capture's rows, one for each update of play. The probe collapsed
    /// the pause between two of its rows; the pause's darkening and brightening play beneath it, as the cartridge's do.
    /// </summary>
    internal static void PlayAcrossThePause(GlitchPlay play, CaptureCase recorded, string label, Func<PauseScreen, GameAction[]> inThePause,
        params (string Column, Func<Samus, string> Actual)[] also)
    {
        int Column(string name) => Array.IndexOf(recorded.Header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int yColumn) = (Column("frame"), Column("x"), Column("y"));
        int[] alsoColumns = [.. also.Select(column => Column(column.Column))];
        Samus samus = play.Samus;
        long passes = play.Session.EnemyPasses;
        int row = 0;
        for (int update = 0; row < recorded.Rows.Count; update++)
        {
            if (update == recorded.Rows.Count + 2000)
                throw new CheckFailedException($"{label}: play did not come back from the pause.");
            string[] fields = recorded.Rows[row];
            int frame = int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture);
            bool playing = play.Session.Mode is not PauseScreen { Doing: not (PauseScreen.Phase.Darkening or PauseScreen.Phase.Brightening) };
            play.Step(playing ? recorded.Held(frame) : inThePause((PauseScreen)play.Session.Mode));
            if (play.Session.EnemyPasses == passes)
                continue;
            passes = play.Session.EnemyPasses;
            PixelPosition place = samus.Position;
            string actual = string.Join(",", [$"{Hex(place.X.Whole)}{Hex(place.X.Fraction)}", $"{Hex(place.Y.Whole)}{Hex(place.Y.Fraction)}", .. also.Select(column => column.Actual(samus))]);
            string expected = string.Join(",", [fields[xColumn], fields[yColumn], .. alsoColumns.Select(column => fields[column])]);
            if (actual != expected)
            {
                throw new CheckFailedException($"{label} frame {frame}: {string.Join(",", ["x", "y", .. also.Select(column => column.Column)])} expected {expected}, " +
                    $"got {actual}, in {samus.State.GetType().Name}, moving {samus.Velocity.X},{samus.Velocity.Y}.");
            }

            row++;
        }
    }

    /// <summary>
    /// What she has switched on of what the cartridge's equipped word holds, as it writes it: the Varia Suit 1, the
    /// Spring Ball 2, the Morph Ball 4, the Screw Attack 8, the Gravity Suit $20, the Hi-Jump Boots $100, the Space Jump
    /// $200, the Bombs $1000, the Speed Booster $2000, the Grapple Beam $4000 and the X-ray Scope $8000.
    /// </summary>
    internal static string EquippedWord(Samus samus)
    {
        (string Equipment, int Bit)[] bits =
        [
            (Equipment.VariaSuit, 0x1), (Equipment.SpringBall, 0x2), (Equipment.MorphBall, 0x4), (Equipment.ScrewAttack, 0x8),
            (Equipment.GravitySuit, 0x20), (Equipment.HiJumpBoots, 0x100), (Equipment.SpaceJump, 0x200), (Equipment.Bombs, 0x1000),
            (Equipment.SpeedBooster, 0x2000), (Equipment.GrappleBeam, 0x4000), (Equipment.XrayScope, 0x8000),
        ];
        return Hex(bits.Where(bit => samus.Inventory.IsOn(bit.Equipment)).Sum(bit => bit.Bit));
    }

    /// <summary>Samus's half height standing, as the cartridge's standing pose has it.</summary>
    private const int StandingHalfHeight = 21;

    /// <summary>
    /// A floor at her feet standing at <paramref name="stood"/>, so that she stands where a probe stood her in the air:
    /// its tile, a block solid below the height of her feet and empty above (the shape of a slope as flat as a floor),
    /// and where it goes, written "f", under the columns her body spans, as a room's rows ask of each place.
    /// </summary>
    internal static (Dictionary<string, object> Tile, Func<int, int, char?> Places) StandingFloor(PixelPosition stood)
    {
        int feet = stood.Y.Whole + StandingHalfHeight;
        int row = feet / 16, first = (stood.X.Whole - 5) / 16, last = (stood.X.Whole + 4) / 16;
        return (GlitchRoom.Slope([.. Enumerable.Repeat(feet % 16, 16)], 256, mirrored: false),
            (column, at) => at == row && column >= first && column <= last ? 'f' : null);
    }

    /// <summary>How each case of a capture is played, and how much of it.</summary>
    /// <param name="Plays">Whether each case has a play of its own, or a room's cases share one.</param>
    internal sealed record CaptureRun(CasePlay Plays = CasePlay.Fresh)
    {
        /// <summary>Every update of each case, each in a play of its own.</summary>
        public static CaptureRun Whole { get; } = new();

        /// <summary>
        /// The last update of a case the check plays and compares, where the probe stopped modelling what the
        /// cartridge does after it; every update when there is none.
        /// </summary>
        public Func<CaptureCase, int>? LastFrame { get; init; }

        /// <summary>
        /// The first update of a case the check compares: the updates before it are played, as a probe's set-up that
        /// gave state of its own and moved nothing, and the check's input on the first sets the case as the probe left it.
        /// </summary>
        public int FirstFrame { get; init; } = int.MinValue;

        /// <summary>
        /// Whether her place is compared to its parts of a pixel, or in whole pixels only, where the probe's parts are
        /// what it left out of the cartridge's update.
        /// </summary>
        public bool Parts { get; init; } = true;

        /// <summary>
        /// How a compared column's recorded value is read, by the column's name, where the check compares what it means
        /// rather than the word itself; a column not named is compared as the capture writes it.
        /// </summary>
        public IReadOnlyDictionary<string, Func<string, string>> Readings { get; init; } = new Dictionary<string, Func<string, string>>();

        /// <summary>The recorded <paramref name="value"/> of <paramref name="column"/>, read as <see cref="Readings"/> says.</summary>
        public string Read(string column, string value) => Readings.TryGetValue(column, out Func<string, string>? reading) ? reading(value) : value;
    }

    /// <summary>Whether a case of a capture is played in a play of its own.</summary>
    internal enum CasePlay
    {
        /// <summary>In a play of its own, begun afresh: nothing of one case is left to the next.</summary>
        Fresh,

        /// <summary>
        /// In one play for all the cases in a room, restarted for each as entering the room does: for a check whose
        /// setting gives her all that its cases read, the rest of her left from the case before.
        /// </summary>
        Restarted,
    }

    /// <summary>
    /// One play kept for the cases in one room, restarted for each, and made afresh when the room changes or the case
    /// before left play, as a door's passage begun leaves it.
    /// </summary>
    private sealed class RestartedPlay(GlitchAssets assets) : IDisposable
    {
        private GlitchPlay? _play;
        private GlitchRoom? _room;

        /// <summary>The play, in <paramref name="room"/> with Samus arriving at <paramref name="at"/> facing <paramref name="facing"/>.</summary>
        public GlitchPlay In(GlitchRoom room, PixelPosition at, Facing facing)
        {
            if (_play is not null && ReferenceEquals(room, _room) && _play.Session.Mode is PlayingMode)
            {
                _play.Restart(at, facing);
                return _play;
            }

            _play?.Dispose();
            (_play, _room) = (new GlitchPlay(room, at, facing, assets: assets), room);
            return _play;
        }

        /// <inheritdoc/>
        public void Dispose() => _play?.Dispose();
    }
}
