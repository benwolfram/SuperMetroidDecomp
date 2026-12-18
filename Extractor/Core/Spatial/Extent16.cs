namespace SuperMetroid.Core.Spatial;

/// <summary>An unsigned sixteen-bit size or half-extent (radius) within one coordinate space.</summary>
/// <remarks>
/// This type is the one owner of the spatial family's size representation: sizes and radii share the sixteen-bit
/// axes of <see cref="Position16{TSpace}"/>. The wrap is
/// gameplay-observable: a radius is added to and subtracted from wrapping coordinates to find an actor's edges, and
/// some actors store a negated contour as their radius (the Mama Turtle's shell), which the game then compares
/// unsigned as a large extent.
/// </remarks>
/// <typeparam name="TSpace">The coordinate space the extent is measured in.</typeparam>
public readonly partial record struct Extent16<TSpace>
    where TSpace : ISpatialSpace
{
    /// <summary>The extent of two sizes that must already lie in 0 through 65535.</summary>
    /// <param name="x">The width.</param>
    /// <param name="y">The height.</param>
    public Extent16(int x, int y)
    {
        X = checked((ushort)x);
        Y = checked((ushort)y);
    }

    /// <summary>The width, 0 through 65535.</summary>
    public ushort X { get; init; }

    /// <summary>The height, 0 through 65535.</summary>
    public ushort Y { get; init; }

    /// <summary>No extent.</summary>
    public static Extent16<TSpace> Zero => default;

    /// <summary>The number of cells in a row-major grid of this size.</summary>
    public int Area => X * Y;

    /// <summary>Whether <paramref name="cell"/> lies inside a grid of this size anchored at the origin.</summary>
    public bool Contains(Position16<TSpace> cell) => cell.X < X && cell.Y < Y;

    /// <summary>The row-major index of <paramref name="cell"/>, without a bounds check.</summary>
    public int RowMajorIndex(Position16<TSpace> cell) => cell.Y * X + cell.X;

    /// <summary>The cell at a row-major index in a grid of this width.</summary>
    public Position16<TSpace> CellAtRowMajorIndex(int index) => new(index % X, index / X);
}
