using Godot;

namespace Engine.World;

/// <summary>
/// A light shaped as a picture that changes as what throws it goes from picture to picture (a glow following a visual's
/// animation): one light for each picture it has been given, kept with that picture, the one for the picture shown on
/// and the others off. Godot packs every light's picture into one atlas and builds the atlas again, whole, each time a
/// light is handed a picture not packed in it, and lets go of a picture no light holds: one light handed picture after
/// picture had it built again at nearly every change, 11 ms each time in a room whose heat glow lights it (#4326). Kept
/// with its own light, each picture stays packed, and the atlas is built again only when a picture is first shown.
/// Presentation alone: nothing of play reads it.
/// </summary>
/// <param name="holder">What its lights are made under.</param>
/// <param name="make">Makes a light, set as every one of them is, before it is handed its picture.</param>
public sealed class LightPerPicture(Node holder, Func<PointLight2D> make)
{
    private readonly Dictionary<Texture2D, PointLight2D> _lights = [];
    private PointLight2D? _on;

    /// <summary>
    /// The light of <paramref name="picture"/>, made the first time, with the light shown before it turned off: the
    /// caller sets it (where it stands, its colour, whether it is on).
    /// </summary>
    public PointLight2D Of(Texture2D picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        if (!_lights.TryGetValue(picture, out PointLight2D? light))
        {
            light = make();
            light.Name = $"{light.Name}{_lights.Count}";
            light.Texture = picture;
            holder.AddChild(light);
            _lights[picture] = light;
        }

        if (_on is not null && _on != light)
            _on.Enabled = false;
        _on = light;
        return light;
    }

    /// <summary>Turns off the light shown, if any.</summary>
    public void Off()
    {
        if (_on is not null)
            _on.Enabled = false;
    }
}
