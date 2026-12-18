namespace SuperMetroid.Core.Enemies.YappingMaws;

/// <summary>Animation selection for the Yapping Maw.</summary>
internal static partial class YappingMawAnimationDefinitions
{
    /// <summary>The eight attack bites in the clockwise octant order, starting facing up.</summary>
    internal static readonly IdentityTable<YappingMawAim, YappingMawSegment> Attacks = new(new Dictionary<YappingMawAim, YappingMawSegment>()
    {
        [YappingMawAim.Up] = YappingMawSegment.AttackingUp,
        [YappingMawAim.UpRight] = YappingMawSegment.AttackingUpRight,
        [YappingMawAim.Right] = YappingMawSegment.AttackingRight,
        [YappingMawAim.DownRight] = YappingMawSegment.AttackingDownRight,
        [YappingMawAim.Down] = YappingMawSegment.AttackingDown,
        [YappingMawAim.DownLeft] = YappingMawSegment.AttackingDownLeft,
        [YappingMawAim.Left] = YappingMawSegment.AttackingLeft,
        [YappingMawAim.UpLeft] = YappingMawSegment.AttackingUpLeft,
    });
}
