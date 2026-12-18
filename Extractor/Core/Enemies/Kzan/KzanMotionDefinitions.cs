namespace SuperMetroid.Core.Enemies.Kzan;

/// <summary>How a Kzan's two parts hold together, how its top falls, rests and rises, and how it feels for Samus beneath it (#2149, #2339).</summary>
internal static partial class KzanMotionDefinitions
{
    /// <summary>How long a landed Kzan's top rests before it rises, in updates (#2339).</summary>
    internal const int RiseWait = 64;

    /// <summary>How far a rising Kzan's top moves each update: half a pixel upward (#2339).</summary>
    internal static SignedSixteenSixteen RisingStep { get; } = SignedSixteenSixteen.FromPixelFraction(-1, 2);

    /// <summary>How much faster a falling Kzan's top falls each update: a sixteenth of a pixel (#2339).</summary>
    internal static SignedSixteenSixteen FallAcceleration { get; } = SignedSixteenSixteen.FromPixelFraction(1, 16);

    /// <summary>The fastest a Kzan's top falls: four pixels an update (#2339).</summary>
    internal static SignedSixteenSixteen FastestFall { get; } = SignedSixteenSixteen.FromWholePixels(4);
}
