namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// What a permanent pickup changes in the gameplay frame as its message opens (#2383): a beam shows the newly equipped
/// combination's colours, a suit starts its transformation once its message closes, and every other item changes
/// nothing there, its inventory already applied.
/// </summary>
public abstract partial record CollectiblePickupConsequence
{
    /// <summary>Only the consequences below derive from this.</summary>
    private protected CollectiblePickupConsequence()
    {
    }

    /// <summary>A pickup whose inventory is all it changes.</summary>
    public static CollectiblePickupConsequence Nothing { get; } = new NoChange();

    /// <summary>A beam pickup, which shows the newly equipped combination's colours.</summary>
    public static CollectiblePickupConsequence ShowsEquippedBeams { get; } = new EquippedBeams();

    /// <summary>A suit pickup, whose transformation to <paramref name="suit"/> starts once its message closes.</summary>
    public static CollectiblePickupConsequence TransformsSuit(SamusSuitPickupKind suit) => new SuitTransformation(suit);

    /// <summary>A pickup whose inventory is all it changes.</summary>
    private sealed partial record NoChange : CollectiblePickupConsequence
    {
    }

    /// <summary>A beam pickup.</summary>
    private sealed partial record EquippedBeams : CollectiblePickupConsequence
    {
    }

    /// <summary>A suit pickup.</summary>
    /// <param name="Suit">The suit the transformation reveals.</param>
    private sealed partial record SuitTransformation(SamusSuitPickupKind Suit) : CollectiblePickupConsequence
    {
    }
}
