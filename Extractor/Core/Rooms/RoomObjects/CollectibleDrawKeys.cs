namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The written key of each <see cref="CollectibleDraw"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CollectibleDrawKeys
{
    /// <summary>Each CollectibleDraw member's written key.</summary>
    internal static WrittenKeys<CollectibleDraw> Written { get; } = new(new Dictionary<CollectibleDraw, string>
    {
        [CollectibleDraw.Empty] = "Empty",
        [CollectibleDraw.ChozoOrbDim] = "ChozoOrbDim",
        [CollectibleDraw.ChozoOrbGlowing] = "ChozoOrbGlowing",
        [CollectibleDraw.ChozoOrbBright] = "ChozoOrbBright",
        [CollectibleDraw.ChozoOrbBurst] = "ChozoOrbBurst",
        [CollectibleDraw.EnergyTankBright] = "EnergyTankBright",
        [CollectibleDraw.EnergyTankDim] = "EnergyTankDim",
        [CollectibleDraw.MissileTankDim] = "MissileTankDim",
        [CollectibleDraw.MissileTankBright] = "MissileTankBright",
        [CollectibleDraw.SuperMissileTankDim] = "SuperMissileTankDim",
        [CollectibleDraw.SuperMissileTankBright] = "SuperMissileTankBright",
        [CollectibleDraw.PowerBombTankBright] = "PowerBombTankBright",
        [CollectibleDraw.PowerBombTankDim] = "PowerBombTankDim",
        [CollectibleDraw.SolidPairPrimaryLook] = "SolidPairPrimaryLook",
        [CollectibleDraw.SolidPairAlternateLook] = "SolidPairAlternateLook",
        [CollectibleDraw.FirstDoorPairPrimaryLook] = "FirstDoorPairPrimaryLook",
        [CollectibleDraw.FirstDoorPairAlternateLook] = "FirstDoorPairAlternateLook",
        [CollectibleDraw.SecondDoorPairPrimaryLook] = "SecondDoorPairPrimaryLook",
        [CollectibleDraw.SecondDoorPairAlternateLook] = "SecondDoorPairAlternateLook",
        [CollectibleDraw.ThirdDoorPairPrimaryLook] = "ThirdDoorPairPrimaryLook",
        [CollectibleDraw.ThirdDoorPairAlternateLook] = "ThirdDoorPairAlternateLook",
        [CollectibleDraw.ShotBlockIntact] = "ShotBlockIntact",
        [CollectibleDraw.ShotBlockCracking] = "ShotBlockCracking",
        [CollectibleDraw.ShotBlockDust] = "ShotBlockDust",
    });
}
