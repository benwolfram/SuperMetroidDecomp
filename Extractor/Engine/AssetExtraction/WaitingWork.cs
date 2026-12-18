using System.Collections.Concurrent;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Work handed from the threads that give it to the threads that do it, in the order it is given. A thread waiting for
/// work, or for room to give more, sleeps until there is some: it does not spin first, as a waiting
/// <see cref="BlockingCollection{T}"/>'s threads do. The extractor's waiting threads are many and wait often, and
/// spinning they took the processors from the work they waited for.
/// </summary>
/// <typeparam name="T">A piece of work.</typeparam>
internal sealed partial class WaitingWork<T> : IDisposable
{
    /// <summary>The work given and not yet taken, in the order it was given.</summary>
    private readonly ConcurrentQueue<T> _given = new();

    /// <summary>
    /// Counts the work given and not yet taken, and once the work is complete, one more: a thread that takes that one
    /// finds nothing, and gives it back for the next thread before it leaves.
    /// </summary>
    private readonly Semaphore _waiting = new(0, int.MaxValue);

    /// <summary>Counts the room left for work, where there is a limit to how much may wait.</summary>
    private readonly Semaphore? _room;

    /// <summary>Whether all the work has been given.</summary>
    private volatile bool _complete;

    /// <summary>Work with no limit to how much may wait, or no more than <paramref name="capacity"/>.</summary>
    internal WaitingWork(int? capacity = null)
    {
        if (capacity is not { } most)
            return;
        ArgumentOutOfRangeException.ThrowIfLessThan(most, 1, nameof(capacity));
        _room = new Semaphore(most, most);
    }

    /// <summary>Gives <paramref name="work"/>, once there is room for it.</summary>
    /// <exception cref="InvalidOperationException">All the work has already been given.</exception>
    internal void Add(T work)
    {
        if (_complete)
            throw new InvalidOperationException("Work is given after all of it was.");
        _room?.WaitOne();
        _given.Enqueue(work);
        _waiting.Release();
    }

    /// <summary>Says all the work has been given: each thread taking it leaves once none is left.</summary>
    internal void CompleteAdding()
    {
        _complete = true;
        _waiting.Release();
    }

    /// <summary>The work, each piece to one thread, as it is given, until all of it is given and none is left.</summary>
    internal IEnumerable<T> Taken()
    {
        while (true)
        {
            _waiting.WaitOne();
            if (_given.TryDequeue(out T? work))
            {
                _room?.Release();
                yield return work;
                continue;
            }

            // Woken with nothing waiting: all of it was given and taken. The next thread is woken to see the same.
            _waiting.Release();
            yield break;
        }
    }

    /// <summary>The work given and not yet taken, as it is now.</summary>
    internal T[] Waiting => _given.ToArray();

    /// <summary>Frees the counts; once every thread taking the work has left.</summary>
    public void Dispose()
    {
        _waiting.Dispose();
        _room?.Dispose();
    }
}
