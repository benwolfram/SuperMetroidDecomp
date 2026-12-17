using System.Text.RegularExpressions;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;
using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// Reads through the files of the mods laid over the assets before anything is played with them (#4974): every data file
/// as the game reads it, every file one names found, every file of code run, and, where a mod gives a room, every room of
/// the world built and fitted to the others. So what is wrong in a mod is told as the mods are laid, and not as the room
/// it is in is entered.
/// </summary>
internal static partial class ModCheck
{
    /// <summary>What a file of code a mod holds ends in.</summary>
    public const string CodeEnding = ".luau";

    /// <summary>Reads through the files of the mods laid over <paramref name="content"/> for the game <paramref name="definition"/> is of.</summary>
    /// <exception cref="ContentException">A file is wrong, or names one there is not: the failure says where in which mod.</exception>
    public static void Check(ContentLibrary content, GameDefinition definition)
    {
        IReadOnlyList<(string Path, string Folder)> held = content.HeldByMods;
        foreach ((string path, string folder) in held)
        {
            if (AssetTree.IsData(path))
                CheckNames(content, path, folder);
        }

        var read = new HashSet<string>(StringComparer.Ordinal);
        foreach ((string path, string folder) in held)
        {
            if (read.Add(path) && (AssetTree.IsData(path) || path.EndsWith(CodeEnding, StringComparison.Ordinal)))
                InMod(path, folder, () => Read(content, definition, path));
        }

        (string Path, string Folder)[] rooms = [.. held.Where(file => file.Path.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal))];
        if (rooms.Length == 0)
            return;
        try
        {
            WorldIndex.Of(definition, content);
            definition.CheckRememberedNames(content);
        }
        catch (InvalidOperationException wrong)
        {
            (string path, string folder) = rooms.FirstOrDefault(room => wrong.Message.Contains(room.Path, StringComparison.Ordinal), rooms[0]);
            throw new ContentException(path, wrong.Message, wrong) { InMod = new ModPlace(folder, path, 0) };
        }
    }

    /// <summary>Does <paramref name="act"/> with the file <paramref name="path"/> of the mod laid from <paramref name="folder"/>, whose failure is that file's where it does not say better.</summary>
    private static void InMod(string path, string folder, Action act)
    {
        try
        {
            act();
        }
        catch (Exception failed) when (failed is not (ContentException { InMod: not null } or Rebirth.Scripting.ModCodeException))
        {
            throw new ContentException(path, (failed as ContentException)?.Problem ?? failed.Message, failed) { InMod = new ModPlace(folder, path, 0) };
        }
    }

    /// <summary>Reads the file at <paramref name="path"/> as the game does.</summary>
    private static void Read(ContentLibrary content, GameDefinition definition, string path)
    {
        if (path.EndsWith(CodeEnding, StringComparison.Ordinal))
            content.LoadCode(path, forControls: true);
        else if (path.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal))
            ReadRoom(content, definition, path);
        else if (path == definition.DecisionsFile)
            definition.ReadDecisions(content);
        else if (path == definition.RulesFile)
            definition.ReadRules(content);
        else if (path == definition.EquipmentFile)
            definition.ReadAbilities(content);
        else if (path.StartsWith(definition.LanguagesFolder + "/", StringComparison.Ordinal))
            ReadWords(content, definition, path);
        else if (definition.DataForms.FirstOrDefault(form => form.Takes(path)) is { } form)
            form.Read(content, path);
        else
            DataForm.ReadByWhatItHolds(content, path);
    }

    /// <summary>Reads the language at <paramref name="path"/>, which has every word any other has: one a mod adds it gives in each, as whoever plays in another would come on it missing.</summary>
    private static void ReadWords(ContentLibrary content, GameDefinition definition, string path)
    {
        HashSet<string> names = [.. GameText.Read(content, path).Names];
        foreach (string other in content.DataNamesIn(definition.LanguagesFolder).Select(language => $"{definition.LanguagesFolder}/{language}.json").Where(other => other != path))
        {
            if (names.Except(GameText.Read(content, other).Names).FirstOrDefault() is { } missing)
                throw new ContentException(path, $"adds the words \"{missing}\", which {other} has not: every language is given them.");
        }
    }

    /// <summary>Builds the room at <paramref name="path"/>, and has everything that stands in it read its definition.</summary>
    private static void ReadRoom(ContentLibrary content, GameDefinition definition, string path)
    {
        Room room = definition.CreateRoom(path, content);
        try
        {
            definition.CheckMoments(room.Rules, path);
            ReadThings(content, room);
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>Has every thing beneath <paramref name="node"/> that is made from a definition read it.</summary>
    private static void ReadThings(ContentLibrary content, Node node)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is IReadsDefinition { DataFile.Length: > 0 } thing)
                thing.ReadDefinition(content, thing.DataFile);
            ReadThings(content, child);
        }
    }

    /// <summary>Finds every file the data file <paramref name="path"/> of the mod laid from <paramref name="folder"/> names.</summary>
    private static void CheckNames(ContentLibrary content, string path, string folder)
    {
        JsonValue document;
        try
        {
            document = JsonValue.Parse(File.ReadAllText(Path.Combine(folder, path)));
        }
        catch (JsonReadException wrong)
        {
            throw new ContentException(path, wrong.Message, wrong) { InMod = new ModPlace(folder, path, wrong.Line) };
        }

        Walk(document);

        void Walk(JsonValue value)
        {
            switch (value)
            {
                case JsonObject members:
                    foreach ((string name, JsonValue member) in members.Members)
                    {
                        // What is given as null is taken away: a file named only so need not be there.
                        if (member is JsonNull)
                            continue;
                        Find(name, member.Line);
                        Walk(member);
                    }

                    break;
                case JsonArray items:
                    foreach (JsonValue item in items.Items)
                        Walk(item);
                    break;
                case JsonText text:
                    Find(text.Value, text.Line);
                    break;
            }
        }

        void Find(string name, int line)
        {
            if (!FileName().IsMatch(name) || IsThere(name))
                return;
            throw new ContentException(path, $"names \"{name}\", which there is not.") { InMod = new ModPlace(folder, path, line) };
        }

        bool IsThere(string name) => name.StartsWith("res://", StringComparison.Ordinal) ? ResourceLoader.Exists(name)
            : name.Contains('{', StringComparison.Ordinal) ? content.HasLike(Placeholder().Replace(name, "*")) : content.Has(name);
    }

    /// <summary>A file's name as data gives one: folders parted by '/', and the ending of a kind of file the game reads.</summary>
    [GeneratedRegex(@"^(res://)?[\w{}. -]+(/[\w{}. -]+)+\.(json|png|ogg|wav|room|luau|tscn)$")]
    private static partial Regex FileName();

    /// <summary>A place in a name the game fills in, as the set of graphics a room is drawn with.</summary>
    [GeneratedRegex(@"\{\w+\}")]
    private static partial Regex Placeholder();
}

/// <summary>A thing made from a definition, whose values it can read before it stands in any room.</summary>
internal interface IReadsDefinition
{
    /// <summary>The definition, by its path in the assets tree; empty for a thing with none.</summary>
    string DataFile { get; }

    /// <summary>Reads its values from <paramref name="content"/>'s data file at <paramref name="path"/>, its own from then on.</summary>
    /// <exception cref="ContentException">The file cannot be read as its values.</exception>
    void ReadDefinition(ContentLibrary content, string path);
}
