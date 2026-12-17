using Godot;

namespace Game;

/// <summary>
/// What the HUD draws in an update, in order: pictures, each at its place, and filled rectangles. One that is edged has a dark
/// edge about it, so that it reads over a bright room; every edge lies under everything drawn.
/// </summary>
public sealed class HudDrawing
{
    /// <summary>
    /// One thing drawn: a picture or, with none, a filled rectangle; how much larger than its own size, in whole times; whether
    /// it is edged; and the rows of a picture shown, from and up to, all of them for none.
    /// </summary>
    internal readonly record struct Drawn(Texture2D? Picture, Rect2I Area, Color Colour, int Scale, bool Edged, (int From, int To)? Rows = null);

    internal List<Drawn> All { get; } = [];

    /// <summary>The colour of the edge about a rectangle.</summary>
    public Color Edge { get; init; }

    /// <summary>Draws <paramref name="picture"/> with its corner at <paramref name="at"/>.</summary>
    public void Picture(Texture2D picture, Vector2I at)
    {
        ArgumentNullException.ThrowIfNull(picture);
        All.Add(new Drawn(picture, new Rect2I(at, (Vector2I)picture.GetSize()), Colors.White, 1, Edged: false));
    }

    /// <summary>
    /// Draws a picture that has its own edge, a pixel of it all round: what lies within the edge has its corner at
    /// <paramref name="at"/>. It is drawn <paramref name="scale"/> times its size, in <paramref name="tint"/>.
    /// </summary>
    public void EdgedPicture(Texture2D picture, Vector2I at, Color tint, int scale = 1)
    {
        ArgumentNullException.ThrowIfNull(picture);
        All.Add(new Drawn(picture, new Rect2I(at - new Vector2I(scale, scale), (Vector2I)picture.GetSize() * scale), tint, scale, Edged: true));
    }

    /// <summary>
    /// Draws a figure turning from <paramref name="going"/> to <paramref name="coming"/>, as a counter's wheel turns,
    /// <paramref name="share"/> of the way: two edged pictures of a size (<see cref="EdgedPicture"/>), the one going risen out of
    /// its place as far as the one coming has risen into it.
    /// </summary>
    public void Turning(Texture2D going, Texture2D coming, float share, Vector2I at, Color tint, int scale = 1)
    {
        ArgumentNullException.ThrowIfNull(going);
        ArgumentNullException.ThrowIfNull(coming);
        int height = going.GetHeight(), within = height - 2, cut = Mathf.RoundToInt(share * within);
        if (going == coming || cut <= 0 || cut >= within)
        {
            EdgedPicture(cut >= within ? coming : going, at, tint, scale);
            return;
        }

        Add(going, at - new Vector2I(0, cut * scale), (cut + 1, height));
        Add(coming, at + new Vector2I(0, (within - cut) * scale), (0, cut + 1));
        void Add(Texture2D picture, Vector2I place, (int, int) rows) =>
            All.Add(new Drawn(picture, new Rect2I(place - new Vector2I(scale, scale), (Vector2I)picture.GetSize() * scale), tint, scale, Edged: true, rows));
    }

    /// <summary>Fills <paramref name="area"/>; <paramref name="edge"/> pixels of edge about it, if any.</summary>
    public void Fill(Rect2I area, Color colour, int edge = 0) => All.Add(new Drawn(null, area, colour, edge, edge > 0));
}
