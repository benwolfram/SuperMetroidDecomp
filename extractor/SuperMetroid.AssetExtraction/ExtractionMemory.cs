namespace SuperMetroid.AssetExtraction;

/// <summary>
/// Keeps the memory an extraction takes near what it uses. Its sheets and sounds are painted and rendered in arrays so
/// large that the collector lets them go only as it collects everything, which it puts off for as long as the device has
/// memory to give: on a handheld, which makes its assets beside every other app, it took gigabytes that were in use no
/// longer (#4898). The long work asks after each of its pieces (<see cref="ExtractionWork"/>).
/// </summary>
internal static class ExtractionMemory
{
    /// <summary>How much the memory may grow, in bytes, from one collection of everything to the next.</summary>
    private const long Growth = 512L << 20;

    /// <summary>What was held after the last collection of everything, or has been since where that is less.</summary>
    private static long _held;

    /// <summary>Whether a thread is collecting: one is enough.</summary>
    private static int _collecting;

    /// <summary>Collects everything let go of, where the memory has grown by as much as it may since that was last done.</summary>
    internal static void Keep()
    {
        long now = GC.GetTotalMemory(forceFullCollection: false), held = Volatile.Read(ref _held);
        if (now < held)
            Volatile.Write(ref _held, now);
        if (now - held < Growth || Interlocked.Exchange(ref _collecting, 1) != 0)
            return;
        try
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
            Volatile.Write(ref _held, GC.GetTotalMemory(forceFullCollection: false));
        }
        finally
        {
            Volatile.Write(ref _collecting, 0);
        }
    }
}
