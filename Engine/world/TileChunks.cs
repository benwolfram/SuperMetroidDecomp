using Godot;

namespace Engine.World;

/// <summary>
/// One pass over a room's tiles drawn in pieces of <see cref="Size"/> tiles square, each a canvas item of its own, so
/// that Godot leaves undrawn every piece off the display and a change to some tiles draws again only the pieces they lie
/// in. It lies beneath the node it draws for, which gives it its look: each piece takes that node's material, and the
/// lights that node takes (its light mask); the node draws nothing of its own. The terrain says which pieces show
/// something new (<see cref="Terrain.PiecesChanged"/>).
/// </summary>
public sealed partial class TileChunks : Node2D
{
    /// <summary>The tiles across each piece, and down it.</summary>
    public const int Size = 16;

    private readonly Terrain _terrain;
    private readonly CanvasItem _for;
    private readonly Action<CanvasItem, Rect2I> _draws;
    private Piece[,] _pieces = new Piece[0, 0];

    /// <summary>
    /// Pieces drawing <paramref name="terrain"/>'s tiles for <paramref name="drawnFor"/>, each by
    /// <paramref name="draws"/>: the pass's tiles that lie in a span of rows and columns, drawn on the piece.
    /// </summary>
    public TileChunks(Terrain terrain, CanvasItem drawnFor, Action<CanvasItem, Rect2I> draws)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        ArgumentNullException.ThrowIfNull(drawnFor);
        ArgumentNullException.ThrowIfNull(draws);
        (_terrain, _for, _draws) = (terrain, drawnFor, draws);
        Name = "Pieces";
        UseParentMaterial = true;
    }

    /// <summary>Puts pieces drawing <paramref name="terrain"/>'s tiles beneath <paramref name="drawnFor"/>, as <see cref="TileChunks(Terrain, CanvasItem, Action{CanvasItem, Rect2I})"/>.</summary>
    public static void DrawFor(Terrain terrain, CanvasItem drawnFor, Action<CanvasItem, Rect2I> draws) =>
        drawnFor.AddChild(new TileChunks(terrain, drawnFor, draws), forceReadableName: false, InternalMode.Front);

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        _terrain.PiecesChanged += Changed;
        Changed(null);
    }

    /// <inheritdoc/>
    public override void _ExitTree() => _terrain.PiecesChanged -= Changed;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // The node it draws for may take other lights than it did when the pieces were made (a terrain's layers take
        // none once it is lit).
        if (_pieces.Length > 0 && _pieces[0, 0].LightMask != _for.LightMask)
        {
            foreach (Piece piece in _pieces)
                piece.LightMask = _for.LightMask;
        }
    }

    /// <summary>Draws again the pieces <paramref name="pieces"/> names, by row and column of pieces; every piece for null.</summary>
    private void Changed(IReadOnlyCollection<Vector2I>? pieces)
    {
        if (!_terrain.HasLayout)
            return;
        int rows = (_terrain.Rows + Size - 1) / Size, columns = (_terrain.Columns + Size - 1) / Size;
        if (_pieces.GetLength(0) != rows || _pieces.GetLength(1) != columns)
        {
            foreach (Piece old in _pieces)
            {
                RemoveChild(old);
                old.QueueFree();
            }

            _pieces = new Piece[rows, columns];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var tiles = new Rect2I(column * Size, row * Size, Size, Size);
                    var piece = new Piece(this, tiles) { Name = $"Piece{row}_{column}", LightMask = _for.LightMask };
                    _pieces[row, column] = piece;
                    AddChild(piece);
                }
            }

            return;
        }

        if (pieces is null)
        {
            foreach (Piece piece in _pieces)
                piece.QueueRedraw();
            return;
        }

        foreach (Vector2I at in pieces)
            _pieces[at.Y, at.X].QueueRedraw();
    }

    /// <summary>One piece: the pass's tiles in a span of rows and columns.</summary>
    private sealed partial class Piece(TileChunks of, Rect2I tiles) : Node2D
    {
        public override void _EnterTree() => UseParentMaterial = true;

        public override void _Draw() => of._draws(this, tiles);
    }
}
