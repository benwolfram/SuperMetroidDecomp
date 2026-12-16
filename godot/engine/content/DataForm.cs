using Engine.Actors;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// What the data files at some paths are written as (#4974): a game lists its own, so that a mod's file is read as the
/// game will read it before anything is played with it (<see cref="ModCheck"/>). A file of a kind that lies wherever
/// something names it needs none (<see cref="ReadByWhatItHolds"/>).
/// </summary>
public sealed class DataForm
{
    private readonly string _paths;

    private DataForm(string paths, Action<ContentLibrary, string> read) => (_paths, Read) = (paths, read);

    /// <summary>Reads the file at a path as the game does, and fails as the game would.</summary>
    public Action<ContentLibrary, string> Read { get; }

    /// <summary>
    /// The files at <paramref name="paths"/>, a <c>*</c> standing for any part of one, which <paramref name="read"/> reads.
    /// </summary>
    /// <typeparam name="T">What they are written as, which the reference of what mods reach tells of them by (#5074).</typeparam>
    public static DataForm Of<T>(string paths, Action<ContentLibrary, string> read) => new(paths, read);

    /// <summary>The files at <paramref name="paths"/>, each the values of <typeparamref name="T"/>, which reads itself: <paramref name="makes"/> gives how a new one is filled.</summary>
    /// <typeparam name="T">What they are written as.</typeparam>
    public static DataForm Of<T>(string paths, Func<Action<string>> makes) => new(paths, (content, path) => content.ReadData(path, makes()));

    /// <summary>The files that lie wherever something names them and hold <paramref name="value"/>, which none of another kind does.</summary>
    /// <typeparam name="T">What they are written as.</typeparam>
    private static (string Value, DataForm Form) Holding<T>(string value, Action<ContentLibrary, string> read) => (value, Of<T>(value, read));

    /// <summary>The kinds of file known by what they hold, in the order they are tried.</summary>
    private static readonly (string Value, DataForm Form)[] ByWhatTheyHold =
    [
        Holding<ProjectileTrailData>("every", static (content, path) => ProjectileTrail.Read(content, path)),
        Holding<TimelineData>("steps", static (content, path) => FrameTimeline.Read(content, path)),
        Holding<ShotData>("projectile", static (content, path) => ShotType.Read(content, path)),
        Holding<PixelFontData>("characters", static (content, path) => PixelFont.Read(content, path)),
        Holding<TerrainLayoutData>("tile_size", static (content, path) => TerrainLayout.Read(content, path)),
        Holding<DefinitionData>("scene", ReadDefinition),
    ];

    /// <summary>Whether the file at <paramref name="path"/> is one of these.</summary>
    public bool Takes(string path) => System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(_paths, path, ignoreCase: false);

    /// <summary>
    /// Reads the file at <paramref name="path"/> as the kind of file it is by what it holds, one of those that lie wherever
    /// something names them: a timeline, a trail, a shot, a font, a room's layout, or a definition, which the thing made from
    /// it reads.
    /// </summary>
    /// <exception cref="ContentException">It is none of them, or is wrong.</exception>
    internal static void ReadByWhatItHolds(ContentLibrary content, string path)
    {
        JsonObject? values = null;
        content.ReadData(path, text => values = JsonValue.Parse(text) as JsonObject);
        bool Holds(string name) => values?[name] is not null;
        if (Array.Find(ByWhatTheyHold, each => Holds(each.Value)).Form is { } form)
            form.Read(content, path);
        else
            throw new ContentException(path, "is no data file the game reads: none is kept at that path, and it names no \"scene\" a thing is made from.");
    }

    /// <summary>Has a thing made from the definition at <paramref name="path"/> read it.</summary>
    private static void ReadDefinition(ContentLibrary content, string path)
    {
        Node made = content.MakeFrom(path);
        try
        {
            if (made is IReadsDefinition thing)
                thing.ReadDefinition(content, path);
        }
        finally
        {
            made.Free();
        }
    }
}
