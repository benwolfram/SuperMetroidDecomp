namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The written key of each <see cref="InWorldCollectibleKind"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class InWorldCollectibleKindKeys
{
    /// <summary>Each InWorldCollectibleKind member's written key.</summary>
    internal static WrittenKeys<InWorldCollectibleKind> Written { get; } = new(new Dictionary<InWorldCollectibleKind, string>
    {
        [InWorldCollectibleKind.EnergyTank] = "EnergyTank",
        [InWorldCollectibleKind.MissileTank] = "MissileTank",
        [InWorldCollectibleKind.SuperMissileTank] = "SuperMissileTank",
        [InWorldCollectibleKind.PowerBombTank] = "PowerBombTank",
        [InWorldCollectibleKind.Bombs] = "Bombs",
        [InWorldCollectibleKind.ChargeBeam] = "ChargeBeam",
        [InWorldCollectibleKind.IceBeam] = "IceBeam",
        [InWorldCollectibleKind.HiJumpBoots] = "HiJumpBoots",
        [InWorldCollectibleKind.SpeedBooster] = "SpeedBooster",
        [InWorldCollectibleKind.WaveBeam] = "WaveBeam",
        [InWorldCollectibleKind.SpazerBeam] = "SpazerBeam",
        [InWorldCollectibleKind.SpringBall] = "SpringBall",
        [InWorldCollectibleKind.VariaSuit] = "VariaSuit",
        [InWorldCollectibleKind.GravitySuit] = "GravitySuit",
        [InWorldCollectibleKind.XrayScope] = "XrayScope",
        [InWorldCollectibleKind.PlasmaBeam] = "PlasmaBeam",
        [InWorldCollectibleKind.GrappleBeam] = "GrappleBeam",
        [InWorldCollectibleKind.SpaceJump] = "SpaceJump",
        [InWorldCollectibleKind.ScrewAttack] = "ScrewAttack",
        [InWorldCollectibleKind.MorphBall] = "MorphBall",
        [InWorldCollectibleKind.ReserveTank] = "ReserveTank",
    });
}
