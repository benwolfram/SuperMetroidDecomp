using Engine.Core;

namespace Game.Menus;

/// <summary>
/// The picture of the game the options menu's Graphics page shows beneath its rows at home: a mode kept beneath the
/// menu from when it is come to, which the menu plays an update at a time while the page shows it. The game's own is
/// play of the Landing Site (<see cref="GraphicsPreview"/>).
/// </summary>
public interface IGraphicsPreview
{
    /// <summary>The mode the picture is, kept beneath the menu.</summary>
    GameMode Mode { get; }

    /// <summary>Plays one update of it, with nothing pressed; while <paramref name="blasts"/>, with blasts going off in turn.</summary>
    void Play(bool blasts);
}
