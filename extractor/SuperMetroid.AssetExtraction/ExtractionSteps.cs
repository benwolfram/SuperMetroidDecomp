using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// Tells a watcher a fixed number of steps over a piece of work done in pieces of different weights, on any threads: each
/// piece done tells as many steps as its weight takes the work done across, so the steps follow the weight of the work,
/// not the count of its pieces, and all of them are told once every piece is done, however few the pieces: work of no
/// weight, with no pieces, tells them all at once (#4898).
/// </summary>
internal sealed partial class ExtractionSteps
{
    /// <summary>The weight of every piece together.</summary>
    private readonly long _total;

    /// <summary>How many steps are told over the whole of the work.</summary>
    private readonly int _steps;

    /// <summary>Told once for each step.</summary>
    private readonly Action _step;

    /// <summary>The weight of the pieces done so far.</summary>
    private long _done;

    /// <summary>Steps <paramref name="steps"/> times through <paramref name="step"/> over pieces weighing <paramref name="total"/> together.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The total or the steps are below zero.</exception>
    internal ExtractionSteps(long total, int steps, Action step)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(total);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        _total = total;
        _steps = steps;
        _step = Ensure.NotNull(step);
        // No piece will be done to tell them.
        if (total == 0)
            for (int told = 0; told < steps; told++)
                _step();
    }

    /// <summary>Takes a piece of <paramref name="weight"/> as done, and tells each step its weight crosses.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The weight is below zero.</exception>
    internal void Done(long weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(weight);
        long now = Interlocked.Add(ref _done, weight);
        // The pieces' weights lie end to end, each once, so the steps they cross add up to all of them.
        for (long crossed = Reached(now) - Reached(now - weight); crossed > 0; crossed--)
            _step();
    }

    /// <summary>How many steps the work has reached at <paramref name="done"/> of its weight; never more than all of them.</summary>
    private long Reached(long done) => _total == 0 ? _steps : Math.Min(done, _total) * _steps / _total;
}
