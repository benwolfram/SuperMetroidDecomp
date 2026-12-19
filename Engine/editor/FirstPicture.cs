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
        FirstPictureData values = content.Data<FirstPictureData>(definition);
        List<FirstPictureStep>? steps = values.Timelines?.Values.Select(timeline => timeline.Steps).FirstOrDefault()
            ?? (values.Timeline is { } file && content.Has(file) ? content.Data<FirstPictureData>(file).Steps : null);
        string picture = (steps?.FirstOrDefault()?.Picture ?? values.Picture) ?? "";
        picture = picture.Replace(Enemy.LookPlaceholder, thing.Get("Look").AsString(), StringComparison.Ordinal);
        if (picture.Length == 0 || !content.Has(picture))
            return null;
        Vector2I at = values.PictureOffset is { } offset ? new((int)offset.X, (int)offset.Y) : Vector2I.Zero;
        return (picture, at, content);
    }
}

/// <summary>What a definition, or a timeline's file, says of the picture it is first seen by (<see cref="FirstPicture"/>); the rest of it is passed over.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureData
{
    /// <summary>Its timelines, by name, in its order.</summary>
    public Dictionary<string, FirstPictureTimeline>? Timelines { get; set; }

    /// <summary>The file of its one timeline.</summary>
    public string? Timeline { get; set; }

    /// <summary>The steps of a timeline's file.</summary>
    public List<FirstPictureStep>? Steps { get; set; }

    /// <summary>Its one picture.</summary>
    public string? Picture { get; set; }

    /// <summary>Where its picture is drawn from its place.</summary>
    public FirstPictureOffset? PictureOffset { get; set; }
}

/// <summary>A timeline of a definition, for its steps.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureTimeline
{
    /// <summary>Its steps.</summary>
    public List<FirstPictureStep>? Steps { get; set; }
}

/// <summary>A step of a timeline, for its picture.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureStep
{
    /// <summary>Its picture.</summary>
    public string? Picture { get; set; }
}

/// <summary>Where a picture is drawn from a thing's place.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureOffset
{
    /// <summary>Across.</summary>
    public double X { get; set; }

    /// <summary>Down.</summary>
    public double Y { get; set; }
}
