using System.Collections.Concurrent;

namespace CDS.ScriptChat.Core.Tests;

/// <summary>
/// Stands in for a UI thread: posted work waits until the test runs it, so a test can act in the
/// gap between a reply arriving and the UI hearing about it.
/// </summary>
internal sealed class QueueingSynchronizationContext : SynchronizationContext
{
    private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = [];

    public override void Post(SendOrPostCallback d, object? state) => _queue.Add((d, state));

    /// <summary>Runs posted work until a task completes.</summary>
    /// <param name="task">The task to run to completion.</param>
    public void RunUntilComplete(Task task)
    {
        while (!task.IsCompleted)
        {
            if (!_queue.TryTake(out var work, TimeSpan.FromSeconds(10)))
            {
                throw new TimeoutException("Nothing was posted for ten seconds.");
            }

            work.Callback(work.State);
        }
    }
}
