using Rebirth.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The data file of a room object of the Godot game, given its values, colliders and timelines a part at a time.
/// </summary>
/// <typeparam name="TValues">The class its Godot type reads the file as.</typeparam>
internal sealed partial class EngineObjectFile<TValues>
    where TValues : RoomObjectValues, new()
{
    private readonly EngineAssetTree _tree;
    private readonly string _file;
    private readonly Dictionary<string, TimelineData> _timelines = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Box> _colliders = new(StringComparer.Ordinal);

    /// <summary>The data file <paramref name="file"/>.</summary>
    internal EngineObjectFile(EngineAssetTree tree, string file)
    {
        _tree = tree;
        _file = file;
    }

    /// <summary>The file's values so far.</summary>
    internal TValues Data { get; } = new();

    /// <summary>Gives it values of the class its type reads.</summary>
    internal EngineObjectFile<TValues> With(Action<TValues> give)
    {
        give(Data);
        return this;
    }

    /// <summary>
    /// Says where its pictures' top-left corner lies from where it stands: the offset of pictures cut from an old
    /// enemy's sheet, which all share it.
    /// </summary>
    internal EngineObjectFile<TValues> PictureOffset(EngineSheetPictures pictures)
    {
        Data.PictureOffset = new Point { X = pictures.OffsetX, Y = pictures.OffsetY };
        return this;
    }

    /// <summary>Sizes one of the scene's colliders, from the object's place.</summary>
    internal EngineObjectFile<TValues> Collider(string name, int left, int top, int width, int height)
    {
        _colliders[name] = EngineEnemy.Box(left, top, width, height);
        return this;
    }

    /// <summary>Adds a timeline, under the name the Godot game plays it by.</summary>
    internal EngineObjectFile<TValues> Timeline(string name, TimelineData timeline)
    {
        _timelines[name] = timeline;
        return this;
    }

    /// <summary>Writes the file.</summary>
    internal void Write()
    {
        if (_colliders.Count > 0)
            Data.Colliders = _colliders;
        if (_timelines.Count > 0)
            Data.Timelines = _timelines;
        _tree.WriteData(_file, Data.Serialize());
    }
}
