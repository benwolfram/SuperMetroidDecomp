namespace Rebirth.Values;

/// <summary>
/// The values of a thing that moves by a curve of speeds (<see cref="SpeedCurveData"/>): the curve's data file. The
/// extractor gives every such enemy the one curve the old game has.
/// </summary>
public interface IFollowsSpeedCurve
{
    /// <summary>The data file of the curve of speeds it moves by.</summary>
    string SpeedCurveFile { get; set; }
}
