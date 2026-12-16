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
/// <param name="Paths">The files, by their paths in the assets tree, a <c>*</c> standing for any part of one.</param>
/// <param name="Read">Reads the file at a path as the game does, and fails as the game would.</param>
public sealed record DataForm(string Paths, Action<ContentLibrary, string> Read)
{
    /// <summary>The files at <paramref name="paths"/>, each the values of a class that reads itself: <paramref name="makes"/> gives how a new one is filled.</summary>
    public static DataForm Of(string paths, Func<Action<string>> makes) => new(paths, (content, path) => content.ReadData(path, makes()));

    /// <summary>Whether the file at <paramref name="path"/> is one of these.</summary>
    public bool Takes(string path) => System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(Paths, path, ignoreCase: false);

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
        if (Holds("every"))
            ProjectileTrail.Read(content, path);
        else if (Holds("steps"))
            FrameTimeline.Read(content, path);
        else if (Holds("projectile"))
            ShotType.Read(content, path);
        else if (Holds("characters"))
            PixelFont.Read(content, path);
        else if (Holds("tile_size"))
            TerrainLayout.Read(content, path);
        else if (Holds("scene"))
            ReadDefinition(content, path);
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
