namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// The written key of each <see cref="CeresFloorActorPicture"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CeresFloorActorPictureKeys
{
    /// <summary>Each CeresFloorActorPicture member's written key.</summary>
    internal static WrittenKeys<CeresFloorActorPicture> Written { get; } = new(new Dictionary<CeresFloorActorPicture, string>
    {
        [CeresFloorActorPicture.ElevatorLight] = "ElevatorLight",
        [CeresFloorActorPicture.ElevatorDark] = "ElevatorDark",
        [CeresFloorActorPicture.BabyVertical] = "BabyVertical",
        [CeresFloorActorPicture.BabyRound] = "BabyRound",
        [CeresFloorActorPicture.BabyHorizontal] = "BabyHorizontal",
        [CeresFloorActorPicture.WingsRaised] = "WingsRaised",
        [CeresFloorActorPicture.WingsLowered] = "WingsLowered",
    });
}
