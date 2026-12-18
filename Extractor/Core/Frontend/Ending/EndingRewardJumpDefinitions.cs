namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>Jump, falling and landing actor definitions used after the reward gesture.</summary>
internal static partial class EndingRewardJumpDefinitions
{
    /// <summary>Where the helmeted head is placed as the jump readies it.</summary>
    public static Offset16<ScreenPixels> HelmetedHeadReadied => new(118, 120);
    /// <summary>Where the helmetless head is placed as the jump readies it.</summary>
    public static Offset16<ScreenPixels> HelmetlessHeadReadied => new(120, 120);
    /// <summary>Where the helmeted head is placed as it launches.</summary>
    public static Offset16<ScreenPixels> HelmetedHeadLaunched => new(120, 114);
    /// <summary>Where the helmetless head is placed as it launches.</summary>
    public static Offset16<ScreenPixels> HelmetlessHeadLaunched => new(121, 116);
}
