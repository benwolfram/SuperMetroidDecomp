namespace SuperMetroid.Core.Enemies.Owtch;

/// <summary>Owtch's patrol rules.</summary>
internal static partial class OwtchMovementDefinitions
{
    /// <summary>
    /// The random field a walking Owtch's burial roll starts from: whether it sinks into the ground. The roll adds the
    /// enemy's update count, so the updates it sinks on move on as the count advances.
    /// </summary>
    internal static readonly RandomSampleField SinkRoll = RandomSampleField.OneOf(256);

    /// <summary>
    /// The chance a walking Owtch buries itself on an update (#1619): the lowest six of the 256 values its
    /// <see cref="SinkRoll"/> reaches once advanced by the enemy's frame counter, six updates in 256.
    /// </summary>
    internal static readonly RandomChance Sinks = RandomChance.Lowest(6, SinkRoll);

    /// <summary>
    /// The deepest an Owtch sinks below its walking height, in whole pixels, before it goes underground; an Owtch placed
    /// underground starts this deep.
    /// </summary>
    internal const int MaximumBurialDepth = 16;
}
