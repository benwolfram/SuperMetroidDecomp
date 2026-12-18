using Godot;

namespace Engine.Core;

/// <summary>
/// A filter the window shows the game's picture through: given the picture, it draws it over the window's canvas from its
/// top left to the size of the picture in the game's pixels, in whatever way it draws it.
/// </summary>
public abstract partial class PictureFilter : Node2D
{
    /// <summary>
    /// Shows <paramref name="picture"/>, which holds <paramref name="size"/> of the game's pixels each
    /// <paramref name="scale"/> of its own across, from now on: called again whenever the picture is fitted again.
    /// </summary>
    public abstract void Show(Texture2D picture, Vector2I size, int scale);
}
