namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Runs work that fills the processors the rest of the writing leaves idle: its tasks run on threads of its own, one for
/// each of the processor's, below normal priority, so whatever the writing waits on is not held up by them. Work started in
/// one of its tasks that schedules on the current scheduler (<see cref="Parallel"/>'s loops given
/// <see cref="ExtractionWork.WhereCalled"/>) runs here too. Disposing it ends its threads once every task given has run.
/// </summary>
internal sealed partial class IdleProcessorScheduler : TaskScheduler, IDisposable
{
    /// <summary>The tasks waiting for a thread.</summary>
    private readonly WaitingWork<Task> _waiting = new();

    /// <summary>The threads the tasks run on, guarded by itself.</summary>
    private readonly List<Thread> _threads = [];

    /// <summary>Whether the calling thread is one of a scheduler's.</summary>
    [ThreadStatic]
    private static IdleProcessorScheduler? t_runningFor;

    /// <summary>A scheduler with a thread started for each of the processor's.</summary>
    internal IdleProcessorScheduler() => StartThreads(Environment.ProcessorCount);

    /// <inheritdoc />
    public override int MaximumConcurrencyLevel => Environment.ProcessorCount;

    /// <summary>Runs <paramref name="work"/> here.</summary>
    internal Task Run(Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, this);

    /// <summary>Ends the threads once every task given has run.</summary>
    public void Dispose()
    {
        _waiting.CompleteAdding();
        Thread[] threads;
        lock (_threads)
            threads = [.. _threads];
        foreach (Thread thread in threads)
            thread.Join();
        _waiting.Dispose();
    }

    /// <inheritdoc />
    protected override void QueueTask(Task task) => _waiting.Add(task);

    /// <inheritdoc />
    /// <remarks>A task is run in line only on the scheduler's own threads, so none of its work runs at another's priority.</remarks>
    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) =>
        t_runningFor == this && TryExecuteTask(task);

    /// <inheritdoc />
    protected override IEnumerable<Task> GetScheduledTasks() => _waiting.Waiting;

    /// <summary>Starts threads until there are <paramref name="count"/>.</summary>
    private void StartThreads(int count)
    {
        lock (_threads)
        {
            while (_threads.Count < count)
            {
                var thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = $"Idle processor work {_threads.Count}" };
                thread.Start();
                _threads.Add(thread);
            }
        }
    }

    /// <summary>What each thread does: the tasks waiting, one at a time, until the scheduler is disposed.</summary>
    private void Run()
    {
        t_runningFor = this;
        foreach (Task task in _waiting.Taken())
            TryExecuteTask(task);
    }
}
