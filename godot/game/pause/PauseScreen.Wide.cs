using Engine.Content;
using Engine.Ui;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The map page as wide as the display: the cartridge's frame and grid reach the display's sides, and the map shows
/// through as much more of the opening. The frame's ends are its own; between them, its column of grid
/// and edge just past each end is drawn again as far as it reaches. Only what shows changes: where the map lies, how far
/// it moves and where it stops are the standard screen's, so it moves as the cartridge's does. On a display no wider
/// than the cartridge's there is nothing past its sides, and the map is the standard one.
/// </summary>
public partial class PauseScreen
{
    /// <summary>How wide each end of the backdrop kept as it is is: past its edge, into the grid.</summary>
    private const int WideEnd = 16;

    /// <summary>What the wide map's frame is drawn in: over the area's backdrop, under the map.</summary>
    private Node2D? _wide;

    /// <summary>How far past the standard screen the frame reaches either side as it is drawn, in pixels.</summary>
    private int _wideBy;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // A window set to another shape reaches another way: the frame is drawn again for it.
        if (_wide is not null && WideBy() != _wideBy)
            ShowWide();
        ShowMotion();
    }

    /// <summary>
    /// Shows the map page as wide as the display: the frame drawn out to the display's sides over the backdrop, and the
    /// map's opening and its arrows moved out with it; on the equipment page, the standard frame alone.
    /// </summary>
    private void ShowWide()
    {
        if (_wide is not { } wide)
            return;
        foreach (Node child in wide.GetChildren())
        {
            wide.RemoveChild(child);
            child.QueueFree();
        }

        _wideBy = WideBy();
        int by = _pageShown == Page.Map && _shownArea.Length > 0 ? _wideBy : 0;
        _map?.Widen(by / Data().Map.Cell);
        foreach ((string way, Sprite2D arrow) in _arrows)
        {
            int x = Arrow(way).X;
            arrow.Position = new Vector2(way switch { "left" => x - by, "right" => x + by, _ => x }, arrow.Position.Y);
        }

        if (by == 0)
            return;

        // The backdrop's ends, moved out, and between each and the backdrop as it is, its column past the end drawn again.
        PlacedPictureData backdrop = BackdropOf(_shownArea);
        Texture2D picture = Session.Content.LoadTexture(backdrop.Picture);
        int width = (int)picture.GetWidth(), height = Data().Frame.Min(bar => bar.Y) - backdrop.Y;
        int column = Data().Map.Cell;
        wide.AddChild(new WidePiece("LeftEnd", picture, Backdrop, new Rect2I(0, 0, WideEnd, height), backdrop.X - by, backdrop.Y, WideEnd));
        wide.AddChild(new WidePiece("LeftGrid", picture, Backdrop, new Rect2I(WideEnd, 0, column, height), backdrop.X - by + WideEnd, backdrop.Y, by));
        wide.AddChild(new WidePiece("RightGrid", picture, Backdrop, new Rect2I(width - WideEnd - column, 0, column, height), backdrop.X + width - WideEnd, backdrop.Y, by));
        wide.AddChild(new WidePiece("RightEnd", picture, Backdrop, new Rect2I(width - WideEnd, 0, WideEnd, height), backdrop.X + width - WideEnd + by, backdrop.Y, WideEnd));
    }

    /// <summary>How far past the standard screen the display reaches either side, in whole cells.</summary>
    private int WideBy()
    {
        CanvasItem around = _wide ?? throw NotShown();
        int middle = Data().Map.ScreenWidth / 2, cell = Data().Map.Cell;
        return Math.Max(0, (int)((middle - ScreenLayer.WholeDisplayAround(around).Position.X) / cell) * cell - middle);
    }

    /// <summary>
    /// The part <paramref name="region"/> of <paramref name="picture"/>, at (<paramref name="x"/>, <paramref name="y"/>),
    /// drawn again and again across <paramref name="across"/>, on <paramref name="under"/>, so that the standard frame's
    /// sides under it, which would show through where the picture shows nothing, are hidden.
    /// </summary>
    private sealed partial class WidePiece : Node2D
    {
        private readonly Texture2D _picture;
        private readonly Color _under;
        private readonly Rect2I _region;
        private readonly int _across;

        public WidePiece(string name, Texture2D picture, Color under, Rect2I region, int x, int y, int across)
        {
            (Name, Position, TextureFilter) = (name, new Vector2(x, y), TextureFilterEnum.Nearest);
            (_picture, _under, _region, _across) = (picture, under, region, across);
        }

        public override void _Draw()
        {
            DrawRect(new Rect2(0, 0, _across, _region.Size.Y), _under);
            for (int at = 0; at < _across; at += _region.Size.X)
            {
                var size = new Vector2(Math.Min(_region.Size.X, _across - at), _region.Size.Y);
                DrawTextureRectRegion(_picture, new Rect2(new Vector2(at, 0), size), new Rect2(_region.Position, size));
            }
        }
    }
}
