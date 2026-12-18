namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>
/// The written key of each <see cref="CeresDestructionActorRole"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CeresDestructionActorRoleKeys
{
    /// <summary>Each CeresDestructionActorRole member's written key.</summary>
    internal static WrittenKeys<CeresDestructionActorRole> Written { get; } = new(new Dictionary<CeresDestructionActorRole, string>
    {
        [CeresDestructionActorRole.LargeAsteroids] = "LargeAsteroids",
        [CeresDestructionActorRole.SmallAsteroids] = "SmallAsteroids",
        [CeresDestructionActorRole.Vortex] = "Vortex",
    });
}
