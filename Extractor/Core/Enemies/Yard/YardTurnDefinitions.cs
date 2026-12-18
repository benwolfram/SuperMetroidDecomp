namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>The Maridia Yard's turn geometry and behaviour.</summary>
internal static partial class YardTurnDefinitions
{
    /// <summary>
    /// The corner lookahead and turn animations for each way the Yard crawls. Ordinary turns look seven pixels along
    /// motion.
    /// </summary>
    internal static readonly IdentityTable<YardDirection, YardTurnDefinition> Turns = new(new Dictionary<YardDirection, YardTurnDefinition>
    {
        [YardDirection.OnFloorMovingLeft] = new(new(-7, 0), YardSegment.OutsideTurnOnFloorMovingLeft, YardSegment.InsideTurnOnFloorMovingLeft),
        [YardDirection.OnRightWallMovingDown] = new(new(0, 7), YardSegment.OutsideTurnOnRightWallMovingDown, YardSegment.InsideTurnOnRightWallMovingDown),
        [YardDirection.OnCeilingMovingRight] = new(new(7, 0), YardSegment.OutsideTurnOnCeilingMovingRight, YardSegment.InsideTurnOnCeilingMovingRight),
        [YardDirection.OnLeftWallMovingUp] = new(new(0, -7), YardSegment.OutsideTurnOnLeftWallMovingUp, YardSegment.InsideTurnOnLeftWallMovingUp),
        [YardDirection.OnFloorMovingRight] = new(new(7, 0), YardSegment.OutsideTurnOnFloorMovingRight, YardSegment.InsideTurnOnFloorMovingRight),
        [YardDirection.OnLeftWallMovingDown] = new(new(0, 7), YardSegment.OutsideTurnOnLeftWallMovingDown, YardSegment.InsideTurnOnLeftWallMovingDown),
        [YardDirection.OnCeilingMovingLeft] = new(new(-7, 0), YardSegment.OutsideTurnOnCeilingMovingLeft, YardSegment.InsideTurnOnCeilingMovingLeft),
        [YardDirection.OnRightWallMovingUp] = new(new(0, -7), YardSegment.OutsideTurnOnRightWallMovingUp, YardSegment.InsideTurnOnRightWallMovingUp),
    });
}
