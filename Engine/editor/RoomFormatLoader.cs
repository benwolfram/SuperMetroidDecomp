using Engine.World;
using Godot;

namespace Engine.Editor;

/// <summary>Has Godot's editor open a room's file as a scene (<see cref="RoomEditing.Open"/>).</summary>
/// <remarks>Godot finds it by its being a class of the project's; one a plugin adds itself is dropped as the project's classes are looked through again.</remarks>
[Tool]
[GlobalClass]
public partial class RoomFormatLoader : ResourceFormatLoader
{
    private const string Scene = nameof(PackedScene);

    /// <inheritdoc/>
    public override string[] _GetRecognizedExtensions() => [RoomBuilder.Ending[1..]];

    /// <inheritdoc/>
    public override bool _HandlesType(StringName type) => type == Scene;

    /// <inheritdoc/>
    public override string _GetResourceType(string path) => path.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal) ? Scene : "";

    /// <summary>None: a room is known by its file's path alone, and Godot, told so, writes no file of one beside it.</summary>
    public override long _GetResourceUid(string path) => ResourceUid.InvalidId;

    /// <inheritdoc/>
    public override bool _Exists(string path) => RoomEditing.PathOf(path) is { } room && RoomEditing.Has(room);

    /// <inheritdoc/>
    public override Variant _Load(string path, string originalPath, bool useSubThreads, int cacheMode)
    {
        try
        {
            return RoomEditing.PathOf(path) is { } room ? RoomEditing.Open(room) : (long)Error.FileUnrecognized;
        }
        catch (Exception failure) when (failure is Content.ContentException or InvalidOperationException)
        {
            // Godot is told the file cannot be read, and its user why.
            GD.PushError(failure.Message);
            return (long)Error.ParseError;
        }
    }
}
