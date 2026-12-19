using Engine.Content;
using Engine.Mods;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Rebirth.Scripting;

namespace Game.Tests.Randomizer;

/// <summary>
/// The project's Randomizer mod as the checks use it (#5242): the game's content with the mod laid over it, and the mod's
/// code, with its own checks (<c>Mods/randomizer/Tests</c>), run as a job of the mod's is run, given the worker
/// (<see cref="ModeWorker"/>). The game's checks of a randomizer game read what the mod lays from its own code
/// (<c>tests/layouts.luau</c>), so that no check writes the mod's data again.
/// </summary>
internal static class RandomizerMod
{
    private static readonly string Release = RepositoryFolder.Of("Mods", "randomizer", "Release", "2.0.2");
    private static readonly string Checks = RepositoryFolder.Of("Mods", "randomizer", "Tests");

    /// <summary>The game's content with the mod laid over it.</summary>
    public static ContentLibrary Content()
    {
        var content = ContentLibrary.ForProject();
        content.LayOver([Release]);
        return content;
    }

    /// <summary>What the function <paramref name="function"/> of the mod's file <paramref name="file"/> gives, given the worker and then <paramref name="given"/>.</summary>
    public static ModValue Call(string file, string function, params ModValue[] given)
    {
        ContentLibrary content = Content();
        var worker = new ModeWorker(content, ModeWorld.Of(WorldIndex.Of(ProjectDefinition.Loaded, content), content));
        var things = new ModThings("randomizer", Source, static (_, _) => { });
        try
        {
            int module = things.Code.Require(file);
            int called = things.Code.Find(module, function) ?? throw new InvalidOperationException($"{file} gives no function \"{function}\".");
            Span<ModValue> told = new ModValue[1];
            return things.Code.Call(called, [ModValue.Of(things.Add(0, "worker", worker)), .. given], told) > 0 ? told[0] : ModValue.Nil;
        }
        finally
        {
            things.Code.Dispose();
        }
    }

    /// <summary>The mod's job that makes a world (<c>generate.luau</c>), running, given <paramref name="given"/>, as its page runs it.</summary>
    public static ModeJob Generating(params ModValue[] given)
    {
        ContentLibrary content = Content();
        var worker = new ModeWorker(content, ModeWorld.Of(WorldIndex.Of(ProjectDefinition.Loaded, content), content));
        var things = new ModThings("randomizer", Source, static (_, _) => { });
        try
        {
            int module = things.Code.Require("tests/layouts.luau");
            int generator = things.Code.Find(module, "generator") ?? throw new InvalidOperationException("tests/layouts.luau gives no function \"generator\".");
            Span<ModValue> told = new ModValue[1];
            things.Code.Call(generator, [ModValue.Nil], told);
            return new ModeJob(things, told[0], given, worker);
        }
        finally
        {
            things.Code.Dispose();
        }
    }

    /// <summary>Two numbers a way to play draws, each from chance given no seed (<c>mode:random()</c>).</summary>
    public static (double First, double Second) UnseededDraws()
    {
        ContentLibrary content = Content();
        var worker = new ModeWorker(content, ModeWorld.Of(WorldIndex.Of(ProjectDefinition.Loaded, content), content));
        var mode = new ScriptedMode("modes/randomizer.json", []);
        var things = new ModThings("randomizer", Source, static (_, _) => { });
        try
        {
            int module = things.Code.Require("tests/layouts.luau");
            int unseeded = things.Code.Find(module, "unseeded") ?? throw new InvalidOperationException("tests/layouts.luau gives no function \"unseeded\".");
            Span<ModValue> told = new ModValue[2];
            things.Code.Call(unseeded, [ModValue.Of(things.Add(0, "worker", worker)), ModValue.Of(things.Add(0, "mode", mode))], told);
            return (told[0].Number, told[1].Number);
        }
        finally
        {
            things.Code.Dispose();
            mode.Free();
        }
    }

    /// <summary>The objectives the mod lays, as the layout holds them: every one, or those of OBJECTIVES' <paramref name="choice"/>, drawn from <paramref name="seed"/>.</summary>
    public static IReadOnlyList<LayoutObjective> Objectives(string? choice = null, int seed = 1)
    {
        ModValue laid = choice is null ? Call("tests/layouts.luau", "objectives") : Call("tests/layouts.luau", "objectivesOf", ModValue.Of(choice), ModValue.Of(seed));
        return [.. ModValues.ListOf(laid, ModRecords.FromGameMenusModeObjective).Select(objective =>
            new LayoutObjective(objective.Done, objective.Words, objective.Kind, objective.Room, [.. objective.Cells.Select(cell => cell.ToCell())]))];
    }

    /// <summary>The escape of a randomizer game not of MAP, as the layout holds it.</summary>
    public static LayoutEscape Escape()
    {
        ModeEscape escape = ModRecords.FromGameMenusModeEscape(Call("tests/layouts.luau", "escape"));
        return new LayoutEscape(escape.RecordsAsItBegins, escape.StationsSave, escape.BeamAlsoCarries, escape.Time);
    }

    /// <summary>The sand entries a world of MAP holds Samus across, by the exit.</summary>
    public static Dictionary<ExitRef, ArrivalClamp> SandClamps() =>
        ModValues.ListOf(Call("tests/layouts.luau", "sandClamps"), ModRecords.FromGameMenusModeClamp)
            .ToDictionary(clamp => new ExitRef(clamp.Room, clamp.Exit), clamp => new ArrivalClamp(clamp.Least, clamp.Most));

    /// <summary>The world of <paramref name="index"/> as the pool's map numbered <paramref name="map"/> (from 1) lays it, its items as authored, each area on a map of its own or, <paramref name="joined"/>, all on one.</summary>
    public static WorldLayout Map(WorldIndex index, int map, bool joined = false) =>
        ModRecords.FromGameMenusModeLayout(Call("tests/layouts.luau", "map", ModValue.Of(map), ModValue.Of(joined))).LaidIn(index);

    /// <summary>The places of the items the mod's logic takes only past a lock.</summary>
    public static IReadOnlyList<string> LockedItems() => ModValues.ListOf(Call("tests/layouts.luau", "lockedItems"), static place => place.Text);

    /// <summary>The failures of the mod's file of checks <paramref name="file"/>, run by its harness, each named for its check, with its line.</summary>
    public static IReadOnlyList<string> RunChecks(string file) => ModValues.ListOf(Call("tests/run.luau", "run", ModValue.Of("tests/" + file)), static failure => failure.Text);

    /// <summary>The mod's files of code, and its checks', by their paths: "tests/" the checks', any other the mod's own.</summary>
    private static string Source(string path)
    {
        const string ChecksFolder = "tests/";
        return File.ReadAllText(path.StartsWith(ChecksFolder, StringComparison.Ordinal)
            ? Path.Combine(Checks, path[ChecksFolder.Length..])
            : Path.Combine(Release, path));
    }
}
