namespace SuperMetroid.Core.Enemies.Puyo;

/// <summary>The immutable Puyo hop definitions, independent of animation artwork.</summary>
internal static partial class PuyoHopDefinitions
{
    /// <summary>
    /// Each hop's height, whole pixels moved across each update, launch search step, speed-curve step, airborne behaviour and the speed its drop falls at when a
    /// wall or ceiling cuts it short (#1820): one speed after a small, big or giant hop, faster after the long hop and
    /// slower after a dropped bounce.
    /// </summary>
    internal static readonly Dictionary<PuyoHopType, PuyoHopDefinition> Hops = new()
    {
        [PuyoHopType.NormalSmall] = new(16, 1, QuadraticSpeedCurvePlace.FromMarks(1), QuadraticSpeedCurvePlace.FromMarks(2), PuyoAirborneMovement.NormalShortHop, SignedSixteenSixteen.FromWholePixels(2)),
        [PuyoHopType.NormalBig] = new(32, 1, QuadraticSpeedCurvePlace.FromMarks(1), QuadraticSpeedCurvePlace.FromMarks(2), PuyoAirborneMovement.NormalBigHop, SignedSixteenSixteen.FromWholePixels(2)),
        [PuyoHopType.NormalLong] = new(32, 2, QuadraticSpeedCurvePlace.FromMarks(2), QuadraticSpeedCurvePlace.FromMarks(3), PuyoAirborneMovement.NormalLongHop, SignedSixteenSixteen.FromWholePixels(3)),
        [PuyoHopType.Giant] = new(128, 1, QuadraticSpeedCurvePlace.FromMarkFraction(5, 4), QuadraticSpeedCurvePlace.FromMarks(2), PuyoAirborneMovement.GiantHop, SignedSixteenSixteen.FromWholePixels(2)),
        [PuyoHopType.Dropping] = new(0, 0, QuadraticSpeedCurvePlace.Start, QuadraticSpeedCurvePlace.FromMarks(0), PuyoAirborneMovement.Dropping, SignedSixteenSixteen.FromWholePixels(1)),
        [PuyoHopType.DroppedSmall] = new(16, 1, QuadraticSpeedCurvePlace.FromMarks(1), QuadraticSpeedCurvePlace.FromMarkFraction(7, 4), PuyoAirborneMovement.Dropped, SignedSixteenSixteen.FromPixelFraction(7, 4)),
        [PuyoHopType.DroppedBig] = new(21, 1, QuadraticSpeedCurvePlace.FromMarks(1), QuadraticSpeedCurvePlace.FromMarkFraction(7, 4), PuyoAirborneMovement.Dropped, SignedSixteenSixteen.FromPixelFraction(7, 4)),
    };
}
