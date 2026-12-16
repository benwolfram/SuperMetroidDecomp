using System.Collections.Concurrent;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The extraction's long loops: each runs its pieces at once, handed out one at a time in order, on the scheduler of the
/// work that runs it, the memory each piece is done with let go of as it ends (<see cref="ExtractionMemory"/>).
/// </summary>
internal static partial class ExtractionWork
{
    /// <summary>
    /// Runs <paramref name="body"/> for each index of a range at once, each a piece of work, handed out one at a time in
    /// order (<see cref="OneAtATime"/>), on the scheduler of the work that runs the loop (<see cref="WhereCalled"/>).
    /// </summary>
    internal static void For(int from, int to, Action<int> body) =>
        Parallel.ForEach(OneAtATime(from, to), WhereCalled, index =>
        {
            body(index);
            ExtractionMemory.Keep();
        });

    /// <summary>
    /// Runs <paramref name="body"/> for each index of a range at once, each thread with what <paramref name="local"/>
    /// makes for it, each index a piece of work handed out one at a time in order (<see cref="OneAtATime"/>), on the
    /// scheduler of the work that runs the loop (<see cref="WhereCalled"/>).
    /// </summary>
    internal static void For<TLocal>(int from, int to, Func<TLocal> local, Func<int, ParallelLoopState, TLocal, TLocal> body, Action<TLocal> finished) =>
        Parallel.ForEach(OneAtATime(from, to), WhereCalled, local, (index, state, own) =>
        {
            own = body(index, state, own);
            ExtractionMemory.Keep();
            return own;
        }, finished);

    /// <summary>
    /// Has a loop run on the scheduler of the work that runs it: the thread pool for an extraction's, and the
    /// processors left idle for the Godot game's sounds and music, written alongside everything else
    /// (<c>Engine.IdleProcessorScheduler</c>). A loop given no options runs on the thread pool, whatever its caller runs on.
    /// </summary>
    internal static ParallelOptions WhereCalled => new() { TaskScheduler = TaskScheduler.Current };

    /// <summary>
    /// The indices from <paramref name="from"/> to before <paramref name="to"/>, each taken by the next thread free, in
    /// order. An extraction's pieces are few and long (a song, a sheet of pictures): handed out in growing runs, as
    /// <c>Parallel.For</c> hands out a range, one thread can take several of the longest together while the others run out
    /// of work.
    /// </summary>
    private static OrderablePartitioner<int> OneAtATime(int from, int to) =>
        Partitioner.Create(Enumerable.Range(from, Math.Max(0, to - from)), EnumerablePartitionerOptions.NoBuffering);
}
