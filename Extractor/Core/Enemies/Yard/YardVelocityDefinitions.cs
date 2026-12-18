namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>Yard's eight-direction crawling sign selection and its aggressive crawl speed.</summary>
public static partial class YardVelocityDefinitions
{
    /// <summary>
    /// The speed a kicked Yard crawls at after it lands, two and a quarter pixels per update.
    /// </summary>
    internal static readonly SignedEightEight AggressiveCrawlSpeed = SignedEightEight.FromPixelFraction(9, 4);
}
