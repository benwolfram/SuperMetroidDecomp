using Engine.Content;
using Engine.Core;
using Engine.World;
using Godot;

namespace Engine.Editor;

/// <summary>
/// What the editor's rooms are read from and saved to: the project's own files, or a mod laid over them, whose folder
/// then holds only what the mod has otherwise than the game.
/// </summary>
public static class RoomEditing
{
    /// <summary>The folder of the mod whose rooms are edited; null while they are the game's own.</summary>
    public static string? Mod { get; private set; }

    private static IReadOnlyList<PlacedKind> Kinds =>
        ResourceLoader.Load<GameDefinition>(ProjectSettings.GetSetting(GameLoop.GameDefinitionSetting).AsString()).AllPlacedKinds;

    /// <summary>Edits the rooms as the mod in <paramref name="folder"/> has them; the game's own for null.</summary>
    /// <exception cref="ContentException">The mod's files cannot be laid over the game's.</exception>
    public static void UseMod(string? folder)
    {
        ContentLibrary.ForEditor.LayOverChanged(folder is null ? [] : [folder]);
        Mod = folder;
    }

    /// <summary>The path in the assets tree of the room the editor has at <paramref name="scene"/>, a path of the project's; null for what is no room.</summary>
    public static string? PathOf(string scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        string own = OwnFiles.Folder + "/";
        return scene.StartsWith(own, StringComparison.Ordinal) && scene.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal) ? scene[own.Length..] : null;
    }

    /// <summary>Where the editor has the room whose path in the assets tree is <paramref name="path"/>: among the project's files, though a mod alone has it.</summary>
    public static string SceneOf(string path) => OwnFiles.Folder + "/" + path;

    /// <summary>Whether there is a room at <paramref name="path"/> of the assets tree, the game's or the mod's.</summary>
    public static bool Has(string path) => ContentLibrary.ForEditor.Has(path);

    /// <summary>The room at <paramref name="path"/>, as a scene to edit.</summary>
    /// <exception cref="ContentException">It cannot be built.</exception>
    public static PackedScene Open(string path)
    {
        Room room = new RoomBuilder(ContentLibrary.ForEditor, Kinds, forEditing: true).Build(path);
        try
        {
            return RoomWriter.Pack(room);
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>Saves <paramref name="scene"/> as the room at <paramref name="path"/>: whole among the project's files, or what differs from them in the mod's.</summary>
    /// <exception cref="InvalidDataException">The scene holds what a room's file cannot, or a mod cannot make of the game's room what it has become.</exception>
    public static void Save(PackedScene scene, string path)
    {
        ContentLibrary content = ContentLibrary.ForEditor;
        string text = new RoomWriter(content, Kinds).Write(scene);
        if (Mod is null)
        {
            WriteFile(ProjectSettings.GlobalizePath(SceneOf(path)), text);
            content.ReplaceOwn(path, text);
            return;
        }

        string file = Path.Combine(Mod, path);
        if (content.OwnText(path) is { } beneath)
            text = Rebirth.Json.JsonLayers.Difference(text, beneath);
        WriteFile(file, text);
        UseMod(Mod);
    }

    private static void WriteFile(string file, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }
}
