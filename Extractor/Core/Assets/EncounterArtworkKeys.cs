namespace SuperMetroid.Core.Assets;

/// <summary>
/// The written key of each <see cref="EncounterArtwork"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class EncounterArtworkKeys
{
    /// <summary>Each EncounterArtwork member's written key.</summary>
    internal static WrittenKeys<EncounterArtwork> Written { get; } = new(new Dictionary<EncounterArtwork, string>
    {
        [EncounterArtwork.Gunship] = "Gunship",
        [EncounterArtwork.Crocomire] = "Crocomire",
        [EncounterArtwork.BombTorizo] = "BombTorizo",
        [EncounterArtwork.GoldenTorizo] = "GoldenTorizo",
        [EncounterArtwork.CeresElevatorDoor] = "CeresElevatorDoor",
        [EncounterArtwork.CeresEscape] = "CeresEscape",
        [EncounterArtwork.RidleyStatue] = "RidleyStatue",
        [EncounterArtwork.PhantoonStatue] = "PhantoonStatue",
    });

    /// <summary>The EncounterArtwork members in the order the assets list them (#2567), written out beside the keys so reordering the members never reorders an extracted sheet or document.</summary>
    internal static IReadOnlyList<EncounterArtwork> ListedOrder { get; } =
    [
        EncounterArtwork.Gunship,
        EncounterArtwork.Crocomire,
        EncounterArtwork.BombTorizo,
        EncounterArtwork.GoldenTorizo,
        EncounterArtwork.CeresElevatorDoor,
        EncounterArtwork.CeresEscape,
        EncounterArtwork.RidleyStatue,
        EncounterArtwork.PhantoonStatue,
    ];
}
