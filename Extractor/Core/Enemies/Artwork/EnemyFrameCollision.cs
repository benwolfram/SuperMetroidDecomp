using System.Collections;

namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>
/// A family's extracted frames mapped to their ordered collision elements (components or hitboxes); a frame outside the
/// table has no collision.
/// </summary>
internal sealed partial class EnemyFrameCollision<TElement> : IEnumerable<KeyValuePair<EnemyFrameId, TElement[]>>
{
    /// <summary>Each frame's collision elements, in order.</summary>
    private readonly Dictionary<EnemyFrameId, TElement[]> _elements = [];

    /// <summary>Records <paramref name="frame"/>'s collision elements; a frame is recorded once.</summary>
    internal void Add(EnemyFrameId frame, TElement[] elements) => _elements.Add(frame, elements);

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<EnemyFrameId, TElement[]>> GetEnumerator() => _elements.GetEnumerator();

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
