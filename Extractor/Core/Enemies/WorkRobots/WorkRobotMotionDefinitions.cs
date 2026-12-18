namespace SuperMetroid.Core.Enemies.WorkRobots;

/// <summary>How a powered WorkRobot walks and falls (#2156).</summary>
internal static partial class WorkRobotMotionDefinitions
{
    /// <summary>How long a powered WorkRobot waits before its animation's first step, in updates (#2182).</summary>
    internal const int FirstStepDelay = 4;

    /// <summary>How far a WorkRobot's touch pushes Samus away from it each update, in pixels (#2182).</summary>
    internal const int TouchPush = 4;

    /// <summary>What gravity adds to a falling powered WorkRobot's speed each airborne update, half a pixel.</summary>
    internal static SignedSixteenSixteen Gravity { get; } = SignedSixteenSixteen.FromPixelFraction(1, 2);
}
