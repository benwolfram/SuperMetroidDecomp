using Engine.World;
using Godot;

namespace Engine.Editor;

/// <summary>Has Godot's editor save a scene opened from a room's file as that file (<see cref="RoomEditing.Save"/>).</summary>
/// <remarks>Godot finds it by its being a class of the project's; one a plugin adds itself is dropped as the project's classes are looked through again.</remarks>
[Tool]
[GlobalClass]
public partial class RoomFormatSaver : ResourceFormatSaver
{
    /// <inheritdoc/>
    public override bool _Recognize(Resource resource) => resource is PackedScene;

    /// <inheritdoc/>
    public override string[] _GetRecognizedExtensions(Resource resource) => resource is PackedScene ? [RoomBuilder.Ending[1..]] : [];

    /// <inheritdoc/>
    public override bool _RecognizePath(Resource resource, string path) => resource is PackedScene && RoomEditing.PathOf(path) is not null;

    /// <inheritdoc/>
    public override Error _Save(Resource resource, string path, uint flags)
    {
        try
        {
            RoomEditing.Save((PackedScene)resource, RoomEditing.PathOf(path)!);
            return Error.Ok;
        }
        catch (Exception failure) when (failure is InvalidDataException or Content.ContentException)
        {
            // Godot is told the room was not saved, and its user what it holds that a room cannot.
            GD.PushError(failure.Message);
            return Error.InvalidData;
        }
    }
}
