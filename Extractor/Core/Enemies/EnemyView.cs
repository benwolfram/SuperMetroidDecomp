namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The enemies' view of the room: the square the screen shows, <see cref="Extent"/> pixels wide and tall from the
/// camera's top-left corner. Enemy projectiles leave the room once outside it, some enemies sound only inside it, and an
/// enemy counts as on screen by it. A point's place is measured from the camera across the wrapping room space, so a
/// point far enough above or left of the camera reads as outside.
/// </summary>
internal static partial class EnemyView
{
    /// <summary>The view's width and height in pixels: the screen's.</summary>
    internal const int Extent = 256;
}
