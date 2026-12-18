namespace SuperMetroid.Core.Enemies.Crawlers;

/// <summary>How far a crawler probes ahead of its crawl, how it falls and the speed it lands with (#2279).</summary>
internal static partial class CrawlerMotionDefinitions
{
    /// <summary>
    /// The crawl speed, half a pixel per update on each axis, a crawler placed without one takes after its first landing.
    /// </summary>
    internal static readonly PixelVelocity<RoomPixels> DefaultCrawlSpeed =
        new(SignedEightEight.FromPixelFraction(1, 2), SignedEightEight.FromPixelFraction(1, 2));
}
