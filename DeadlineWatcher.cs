namespace TaskHub;

public class DeadlineWatcher : IDisposable
{
    private readonly TaskStore _store;
    private readonly OverdueHandler _notify;
    private readonly CancellationTokenSource _cts = new();
    private readonly HashSet<int> _notified = new();

    public DeadlineWatcher(TaskStore store, OverdueHandler notify)
    {
        _store = store;
        _notify = notify;
        Task.Run(WatchLoop);
    }

    private async Task WatchLoop()
    {
        try
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                await Task.Delay(5000, _cts.Token);
                foreach (var task in _store.Overdue())
                {
                    if (_notified.Add(task.Id))
                        _notify(task);
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}
