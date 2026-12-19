using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Mods;
using Rebirth.Json;
using Rebirth.Scripting;

namespace Game.Menus;

/// <summary>
/// Work a way to play's code has done off the game's own thread (#5242, <c>mode:run_job</c>): one of its functions, run in
/// a state of the code of its own that reaches only what it is given, the worker (<see cref="ModeWorker"/>), and the values
/// it was given. The game goes on while it works, so it is not code that hangs the game, whose notice
/// (<see cref="HungScript"/>) would stand over a game that answers: the player stops it by leaving the way to play that
/// ran it (<see cref="Stop"/>), and it fails there as stopped code does.
/// </summary>
[ModKind("job")]
public sealed partial class ModeJob
{
    private readonly Task<ModValue> _running;

    /// <summary>Guards the code of its state, which the job's thread makes and lets go of, against <see cref="Stop"/> from the game's.</summary>
    private readonly Lock _gate = new();

    /// <summary>The code of its state while it is open; none before it is made and once it is let go of.</summary>
    private LuauMod? _code;

    /// <summary>Whether it was asked to stop.</summary>
    private bool _stopped;

    /// <summary>Runs <paramref name="function"/> of the code of <paramref name="things"/> with <paramref name="worker"/> and then <paramref name="given"/>.</summary>
    /// <exception cref="ArgumentException">A value given holds one of the game's things, which the job's state knows nothing of.</exception>
    public ModeJob(ModThings things, ModValue function, IReadOnlyList<ModValue> given, ModeWorker worker)
    {
        ArgumentNullException.ThrowIfNull(things);
        ArgumentNullException.ThrowIfNull(given);
        ArgumentNullException.ThrowIfNull(worker);
        (string file, string name) = function.Function;
        ModValue[] values = [.. given];
        foreach (ModValue value in values)
            Unthinged(value, "given");
        Func<string, string> source = things.Source;
        string mod = things.Code.Mod;
        _running = Task.Run(() =>
        {
            worker.Begin();
            var job = new ModThings(mod, source, static (_, _) => { });
            lock (_gate)
            {
                _code = job.Code;
                if (_stopped)
                    job.Code.Stop();
            }

            try
            {
                int module = job.Code.Require(file);
                int run = job.Code.Find(module, name) ?? throw new ModCodeException(mod, $"{file}:1: gives no function \"{name}\", which a job runs: a job's function is one its file returns");
                ModValue[] arguments = [ModValue.Of(job.Add(0, "worker", worker)), .. values];
                Span<ModValue> results = new ModValue[1];
                // Stopped as its file was read, which ends that stop with the reading, it is not begun.
                lock (_gate)
                {
                    if (_stopped)
                        throw new ModCodeException(mod, $"{file}:1: stopped by the player before the job began");
                }

                ModValue result = job.Code.Call(run, arguments, results) > 0 ? results[0] : ModValue.Nil;
                Unthinged(result, "gives");
                return result;
            }
            finally
            {
                lock (_gate)
                    _code = null;
                job.Code.Dispose();
            }
        });
    }

    /// <summary>
    /// Stops it where it is, as the player leaves the way to play that ran it: it fails there, as stopped code does. Nothing
    /// is done to one that is over; one not yet begun is stopped as it begins.
    /// </summary>
    public void Stop()
    {
        lock (_gate)
        {
            _stopped = true;
            _code?.Stop();
        }
    }

    /// <summary>Whether it is over: its function has given its result, or failed.</summary>
    internal bool IsOver => _running.IsCompleted;

    /// <summary>Why it failed, once it is over; none for one that gave its result.</summary>
    internal Exception? FailedWith => _running.IsFaulted ? _running.Exception!.InnerException : null;

    /// <summary>Whether it is done: its function has given its result, or failed.</summary>
    /// <returns>Whether it is done.</returns>
    [ForMods]
    private bool IsDone() => IsOver;

    /// <summary>What its function gave, once it is done; where it failed, it fails here as it did.</summary>
    /// <returns>The first value its function gave; nil for none.</returns>
    [ForMods]
    private ModValue Result()
    {
        if (!_running.IsCompleted)
            throw new InvalidOperationException("The job is not done: ask is_done first.");
        return _running.GetAwaiter().GetResult();
    }

    /// <summary>Fails for a value that holds one of the game's things, which code of another state knows nothing of.</summary>
    private static void Unthinged(ModValue value, string how)
    {
        if (value.Kind == ModValueKind.Thing)
            throw new ArgumentException($"A job is {how} one of the game's things, which the other state of the code knows nothing of.");
        if (value.Kind != ModValueKind.Table)
            return;
        foreach ((ModValue key, ModValue each) in value.Entries)
        {
            Unthinged(key, how);
            Unthinged(each, how);
        }
    }
}

/// <summary>
/// What a job's function is given first (#5242): all that its state of the code reaches of the game. It reads the content's
/// data files, the world as authored, and draws seeded chance, and it reads how long it has worked.
/// </summary>
/// <param name="content">The content whose data files it reads.</param>
/// <param name="world">The world, as read on the game's own thread.</param>
[ModKind("worker")]
public sealed partial class ModeWorker(ContentLibrary content, ModeWorld world)
{
    /// <summary>When the job began, by the clock that only goes forward; none before it is first asked, where no job began it.</summary>
    private long? _began;

    /// <summary>The job begins: the time it has worked is counted from here.</summary>
    internal void Begin() => _began = Stopwatch.GetTimestamp();

    /// <summary>A data file of the content, as the mods switched on lay it, read as a table.</summary>
    /// <param name="path">The file, by its path, as "randomizer/logic.json".</param>
    /// <returns>What it holds: an object as a table by its names, an array as one by 1 to its count.</returns>
    [ForMods]
    private ModValue ReadData(string path) => ModeData.Read(content, path);

    /// <summary>The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.</summary>
    /// <returns>The world.</returns>
    [ForMods]
    private ModeWorld World() => world;

    /// <summary>Chance drawn from <paramref name="seed"/>: the same seed draws the same numbers.</summary>
    /// <param name="seed">What the numbers are drawn from.</param>
    /// <returns>What draws them.</returns>
    [ForMods]
    private ModeRandom Random(int seed) => new(seed);

    /// <summary>
    /// How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time
    /// of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the
    /// Randomizer's seconds out on a phone before it had worked them (#5269).
    /// </summary>
    /// <returns>The seconds.</returns>
    [ForMods]
    private double SecondsSpent() => Stopwatch.GetElapsedTime(_began ??= Stopwatch.GetTimestamp()).TotalSeconds;
}

/// <summary>Chance drawn from a seed (#5242, <c>random</c>): the same seed draws the same numbers, in the same order.</summary>
/// <param name="seed">What its numbers are drawn from.</param>
[ModKind("random")]
public sealed partial class ModeRandom(int seed)
{
    private readonly Random _random = new(seed);

    /// <summary>A whole number from 0 up to, and not, <paramref name="count"/>.</summary>
    /// <param name="count">How many numbers there are to draw from, 1 or more.</param>
    /// <returns>The number drawn.</returns>
    [ForMods]
    private int Below(int count) => count >= 1 ? _random.Next(count) : throw new ArgumentException($"A number is drawn from 1 or more, and {count} were given.");
}

/// <summary>A data file of the content read as a table, for code (#5242, <c>read_data</c>): its JSON read where it is read, and nowhere else.</summary>
public static class ModeData
{
    /// <summary>The data file <paramref name="path"/> of <paramref name="content"/>, as the mods switched on lay it, as a table: read once, and the same table given every time after.</summary>
    /// <exception cref="ContentException">There is no such file, or it cannot be read.</exception>
    public static ModValue Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Read(path, static text => Of(JsonValue.Parse(text)));
    }

    private static ModValue Of(JsonValue value) => value switch
    {
        JsonObject named => ModValue.Of([.. named.Members.Select(member => new KeyValuePair<ModValue, ModValue>(ModValue.Of(member.Key), Of(member.Value)))]),
        JsonArray array => ModValue.Of([.. array.Items.Select((item, at) => new KeyValuePair<ModValue, ModValue>(ModValue.Of((double)(at + 1)), Of(item)))]),
        JsonText text => ModValue.Of(text.Value),
        JsonNumber number => ModValue.Of(number.Value),
        JsonBoolean truth => ModValue.Of(truth.Value),
        _ => ModValue.Nil,
    };
}
