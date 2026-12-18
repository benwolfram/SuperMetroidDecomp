using System.Collections.Immutable;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// One look of the picture a collectible kind shows where it lies (#1538, #1994): every item but the four tanks, whose
/// pictures are blocks the room loads. A collectible shows its own kind's picture whatever was set up before it.
/// </summary>
/// <param name="Kind">The collectible kind, one that shows its own picture.</param>
/// <param name="Look">Which of its two alternating looks the picture shows.</param>
public readonly partial record struct CollectiblePicture(InWorldCollectibleKind Kind, CollectibleLook Look)
{
    /// <summary>The collectible kind.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The kind's picture is a block the room loads, not its own.</exception>
    public InWorldCollectibleKind Kind { get; } = CollectibleDefinitions.Items[Kind].Picture == CollectiblePictureSource.OwnPicture ? Kind
        : throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "The collectible's picture is a block the room loads, not its own.");

    /// <summary>The look.</summary>
    public CollectibleLook Look { get; } = Look;
}
