namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// One family of room-object frames and its drawing (#1862, #2034): the block shape each frame draws, each cell colliding
/// as the shape says, and the extracted picture (#1557) each frame shows, which the room's drawing holds under the draw
/// (#2571): the family's catalog lists its pictures (<see cref="IRoomObjectFamilyPictures"/>) when World composes the
/// room's drawing. A family's room objects draw their frames through it, and a draw names the family it belongs to
/// (<see cref="RoomObjectFrameDraw{TFrame}"/>).
/// </summary>
/// <typeparam name="TFrame">The family's frame: an enum of its frames, or a record of what varies between them.</typeparam>
internal partial class RoomObjectDrawFamily<TFrame> where TFrame : struct
{
    /// <summary>The block shape of each frame.</summary>
    private readonly Func<TFrame, RoomBlockShape> _shape;

    /// <summary>A family of frames shaped by <paramref name="shape"/>, each pictured as the room's drawing pictures its draw.</summary>
    /// <param name="name">The family's name in diagnostics.</param>
    /// <param name="shape">The block shape of each frame.</param>
    internal RoomObjectDrawFamily(string name, Func<TFrame, RoomBlockShape> shape)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        _shape = Ensure.NotNull(shape);
    }

    /// <summary>The family's name in diagnostics.</summary>
    internal string Name { get; }

    /// <summary>The shape <paramref name="shapes"/> give <paramref name="frame"/>.</summary>
    /// <exception cref="InvalidOperationException">The frame has no shape.</exception>
    internal static RoomBlockShape Defined(IReadOnlyDictionary<TFrame, RoomBlockShape> shapes, TFrame frame) =>
        Ensure.NotNull(shapes).TryGetValue(frame, out RoomBlockShape? shape)
            ? shape
            : throw new InvalidOperationException($"Undefined {typeof(TFrame).Name} {frame}.");

    /// <summary>The draw of <paramref name="frame"/>.</summary>
    internal RoomObjectFrameDraw<TFrame> Of(TFrame frame) => new(this, frame);

    /// <summary>The block shape <paramref name="frame"/> draws.</summary>
    /// <exception cref="InvalidOperationException">The frame has no shape.</exception>
    internal RoomBlockShape Shape(TFrame frame) => _shape(frame);
}
