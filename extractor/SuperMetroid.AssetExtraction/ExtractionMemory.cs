namespace SuperMetroid.AssetExtraction;

/// <summary>
/// Keeps the memory an extraction takes near what it uses. Its sheets and sounds are painted and rendered in arrays so
/// large that the collector lets them go only as it collects everything, which it puts off for as long as the device has
/// memory to give: on a handheld, which makes its assets beside every other app, it took gigabytes that were in use no
/// longer (#4898). The long work asks after each of its pieces (<see cref="ExtractionWork"/>).
/// </summary>
internal static class ExtractionMemory
{
    /// <summary>
    /// How much the memory may grow, in bytes, from one collection of everything to the next, and how much the pieces
    /// of work that say what they hold may hold together (<see cref="Holding"/>): a sixteenth of the device's memory
    /// less 192 MB, and no less than 64 MB nor more than 512 MB. A device with 12 GB or more collects as seldom as it
    /// did; one with 4 GB collects eight times as often, and takes a tenth longer, to hold 448 MB less of what is let
    /// go (#4898). Half of that again, 32 MB, held little less and took a tenth longer still.
    /// </summary>
    private static readonly long Growth = Math.Clamp((GC.GetGCMemoryInfo().TotalAvailableMemoryBytes >> 4) - (192L << 20), 64L << 20, 512L << 20);

    /// <summary>What was held after the last collection of everything, or has been since where that is less.</summary>
    private static long _held;

    /// <summary>Whether a thread is collecting: one is enough.</summary>
    private static int _collecting;

    /// <summary>The bytes of the pieces of work in hand that said how much they hold (<see cref="Holding"/>). Taken around by <see cref="HeldGate"/>.</summary>
    private static long _inHand;

    /// <summary>Taken around <see cref="_inHand"/>, and waited on, which a <see cref="Lock"/> cannot be.</summary>
    private static readonly object HeldGate = new();

    /// <summary>
    /// Waits until a piece of work that holds <paramref name="bytes"/> at once can be done beside those in hand without
    /// their holding more than <see cref="Growth"/> together, and counts it in hand until what is returned is disposed
    /// of. A piece is never kept from being done alone, however much it holds. Whole rooms' pixels worked on every core
    /// at once were the most the making of the assets ever held; a device with 16 GB still works as many at once (#4898).
    /// </summary>
    internal static InHand Holding(long bytes)
    {
        lock (HeldGate)
        {
            while (_inHand > 0 && _inHand + bytes > Growth)
                Monitor.Wait(HeldGate);
            _inHand += bytes;
        }

        return new InHand(bytes);
    }

    /// <summary>A piece of work counted in hand (<see cref="Holding"/>) until this is disposed of.</summary>
    internal readonly struct InHand(long bytes) : IDisposable
    {
        /// <inheritdoc />
        public void Dispose()
        {
            lock (HeldGate)
            {
                _inHand -= bytes;
                Monitor.PulseAll(HeldGate);
            }
        }
    }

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
