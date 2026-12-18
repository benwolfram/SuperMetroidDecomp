namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>
/// The written key of each <see cref="CeresRearViewActorRole"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CeresRearViewActorRoleKeys
{
    /// <summary>Each CeresRearViewActorRole member's written key.</summary>
    internal static WrittenKeys<CeresRearViewActorRole> Written { get; } = new(new Dictionary<CeresRearViewActorRole, string>
    {
        [CeresRearViewActorRole.LargeAsteroids] = "LargeAsteroids",
        [CeresRearViewActorRole.StationUnderAttack] = "StationUnderAttack",
        [CeresRearViewActorRole.SmallAsteroids] = "SmallAsteroids",
        [CeresRearViewActorRole.Vortex] = "Vortex",
        [CeresRearViewActorRole.RearStars] = "RearStars",
    });
}
