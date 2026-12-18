namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The definition data of Mother Brain's rainbow beam: where it leaves her mouth and how long it holds Samus's shots
/// off. Its colours are extracted (#1557).
/// </summary>
public static partial class MotherBrainBeamDefinitions
{
    /// <summary>
    /// Where the beam's explosions burst from Samus, whom each then follows, in the order they burst: the first beam explosion takes the
    /// first, and the last is followed by the first again (#2258).
    /// </summary>
    public static IReadOnlyList<Offset16<RoomPixels>> ExplosionOffsets { get; } =
        [new(6, 2), new(-4, 5), new(2, -4), new(3, 6), new(-6, -2), new(8, -6), new(0, 7), new(-8, -7)];
}
