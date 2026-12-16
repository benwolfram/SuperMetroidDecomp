using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Rebirth.Json;

namespace Engine.Editor;

/// <summary>
/// The picture a thing placed in a room is seen by in the editor, where nothing plays: the first its definition gives,
/// which is the first step of its first timeline, as it looks in the room it is placed in.
/// </summary>
internal static class FirstPicture
{
    /// <summary>The first picture of what <paramref name="visual"/> is the first visual of, where it lies, and the library its name is read by; null where its definition gives none.</summary>
    public static (string Picture, Vector2I At, ContentLibrary Content)? Of(ActorVisual visual, ContentLibrary content)
    {
        if (visual.GetParent() is not { } thing || thing.GetChildren().OfType<ActorVisual>().First() != visual)
            return null;
        string definition = RoomBuilder.DefinedBy.Select(setting => thing.Get(PlacedKind.PascalCase(setting)).AsString()).FirstOrDefault(file => file.Length > 0) ?? "";
        if (definition.Length == 0 || !content.Has(definition))
            return null;
        if (thing.GetParent()?.GetChildren().OfType<Terrain>().FirstOrDefault() is { } terrain && content.Has(terrain.LayoutFile))
            content = content.DrawnWith(terrain.Graphics);
        JsonObject values = Read(content, definition);
        JsonValue? steps = ((values["timelines"] as JsonObject)?.Members.Select(timeline => (timeline.Value as JsonObject)?["steps"]).FirstOrDefault())
            ?? (values["timeline"] is JsonText file && content.Has(file.Value) ? Read(content, file.Value)["steps"] : null);
        string picture = (((steps as JsonArray)?.Items.FirstOrDefault() as JsonObject)?["picture"] as JsonText ?? values["picture"] as JsonText)?.Value ?? "";
        picture = picture.Replace(Enemy.LookPlaceholder, thing.Get("Look").AsString(), StringComparison.Ordinal);
        if (picture.Length == 0 || !content.Has(picture))
            return null;
        Vector2I at = values["picture_offset"] is JsonObject offset
            ? new((int)((JsonNumber)offset["x"]!).Value, (int)((JsonNumber)offset["y"]!).Value)
            : Vector2I.Zero;
        return (picture, at, content);
    }

    private static JsonObject Read(ContentLibrary content, string file)
    {
        JsonObject? read = null;
        content.ReadData(file, text => read = (JsonObject)JsonValue.Parse(text));
        return read!;
    }
}
