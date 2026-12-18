using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// The view for the enemies: the cartridge's, a square of <see cref="Extent"/> pixels each way from the camera's corner,
/// so reaching further below the screen than the screen shows; and, where play goes by all the display shows (TAS SYNC
/// off, <see cref="Engine.Core.GameSession.PlayView"/>), that besides, so an enemy the wide display shows is in it as
/// one on the standard screen is (#4516). Some enemies count as on screen by it and some sound only inside it.
/// </summary>
public static class EnemyView
{
    /// <summary>The cartridge's view's width and height, in pixels.</summary>
    public const int Extent = 256;

    /// <summary>
    /// Whether the point lies in the view widened by <paramref name="margin"/> pixels on every side, its right and
    /// bottom edges included.
    /// </summary>
    public static bool Contains(Room room, int x, int y, int margin = 0)
    {
        PixelRect view = Of(room);
        return x >= view.Left - margin && x <= view.Right + margin && y >= view.Top - margin && y <= view.Bottom + margin;
    }

    /// <summary>Whether the point lies in the view, its right and bottom edges left out of it.</summary>
    public static bool ContainsBeforeFarEdges(Room room, int x, int y)
    {
        PixelRect view = Of(room);
        return x >= view.Left && x < view.Right && y >= view.Top && y < view.Bottom;
    }

    /// <summary>
    /// A window the cartridge measures about the camera's view (<paramref name="window"/>, in the room's pixels), grown
    /// on each side by as far as the view of play reaches past the camera's there
    /// (<see cref="Engine.Core.GameSession.PlayView"/>): the cartridge's own with TAS SYNC, and taking in all the display
    /// shows besides without it, so an enemy the wide display shows acts in it as one on the standard screen does (#4568).
    /// </summary>
    public static PixelRect AboutPlay(Room room, PixelRect window)
    {
        PixelRect camera = room.Session.Camera.View, play = room.Session.PlayView;
        int left = window.Left - (camera.Left - play.Left), top = window.Top - (camera.Top - play.Top);
        int right = window.Right + (play.Right - camera.Right), bottom = window.Bottom + (play.Bottom - camera.Bottom);
        return new PixelRect(left, top, right - left, bottom - top);
    }

    /// <summary>
    /// The view in <paramref name="room"/>: the cartridge's square, and all play goes by besides, the display too
    /// without TAS SYNC (<see cref="Engine.Core.GameSession.PlayView"/>).
    /// </summary>
    public static PixelRect Of(Room room)
    {
        Camera camera = room.Session.Camera;
        PixelRect play = room.Session.PlayView;
        int left = Math.Min(camera.Left, play.Left), top = Math.Min(camera.Top, play.Top);
        int right = Math.Max(camera.Left + Extent, play.Right), bottom = Math.Max(camera.Top + Extent, play.Bottom);
        return new PixelRect(left, top, right - left, bottom - top);
    }
}
