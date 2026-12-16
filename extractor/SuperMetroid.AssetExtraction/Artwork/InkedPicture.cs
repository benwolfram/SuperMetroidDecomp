using System.Runtime.InteropServices;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One picture as it is composed: its size and the ink each of its pixels is painted in. It says which of a set's colours
/// each pixel shows and not what that colour is, which the set says once for all its pictures
/// (<see cref="SpriteSheetDocument.Colours"/>). Two pictures of the same size and inks are the same picture.
/// </summary>
internal sealed partial class InkedPicture : IEquatable<InkedPicture>
{
    /// <summary>Each pixel's ink, row by row from the top; <see cref="ComposedInk.None"/> where nothing is painted.</summary>
    private readonly ComposedInk[] inks;

    /// <summary>A hash of the size and the inks, taken once.</summary>
    private readonly int hash;

    /// <summary>The picture of <paramref name="size"/> whose pixels are painted in <paramref name="inks"/>, which it keeps.</summary>
    /// <exception cref="ArgumentException">The inks are not one for each pixel.</exception>
    internal InkedPicture(Extent16<ImagePixels> size, ComposedInk[] inks)
    {
        Ensure.LengthEqual<ComposedInk>(Ensure.NotNull(inks), size.X * size.Y);
        Size = size;
        this.inks = inks;
        var content = new HashCode();
        content.Add(size);
        content.AddBytes(MemoryMarshal.AsBytes(inks.AsSpan()));
        hash = content.ToHashCode();
    }

    /// <summary>
    /// The pictures of the families of sheets now composed (<see cref="Sharing"/>), each by itself: none outside a
    /// composition, where equal pictures are not shared.
    /// </summary>
    private static readonly AsyncLocal<System.Collections.Concurrent.ConcurrentDictionary<InkedPicture, InkedPicture>?> shared = new();

    /// <summary>
    /// Has equal pictures of different sheets held once (<see cref="Shared"/>) by the work begun from here until what
    /// is returned is disposed of: the rooms' sheets paint the same blocks in different colours, and held each its own
    /// copy, some 64 MB of them (#4898).
    /// </summary>
    internal static IDisposable Sharing()
    {
        shared.Value = new();
        return new SharingEnds();
    }

    /// <summary>This picture, or the equal picture another sheet of the composition holds already.</summary>
    internal InkedPicture Shared() => shared.Value is { } held ? held.GetOrAdd(this, this) : this;

    /// <summary>Ends a sharing (<see cref="Sharing"/>).</summary>
    private sealed partial class SharingEnds : IDisposable
    {
        /// <inheritdoc />
        public void Dispose() => shared.Value = null;
    }

    /// <summary>The picture's width and height; zero for an empty picture.</summary>
    internal Extent16<ImagePixels> Size { get; }

    /// <summary>Each pixel's ink, row by row from the top; <see cref="ComposedInk.None"/> where nothing is painted.</summary>
    internal ReadOnlySpan<ComposedInk> Inks => inks;

    /// <inheritdoc/>
    public bool Equals(InkedPicture? other) => other is not null
        && (ReferenceEquals(this, other) || (hash == other.hash && Size == other.Size
            && MemoryMarshal.AsBytes(inks.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(other.inks.AsSpan()))));

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as InkedPicture);

    /// <inheritdoc/>
    public override int GetHashCode() => hash;
}
