namespace ESixSharp.Infrastructure.Http;

public class RateLimiter : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly int _delayMs;
    private DateTime _lastRequest = DateTime.MinValue;

    public RateLimiter(int maxRequestsPerSecond = 1)
    {
        _delayMs = 1000 / maxRequestsPerSecond;
    }

    public async Task WaitAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var elapsed = (DateTime.UtcNow - _lastRequest).TotalMilliseconds;
            if (elapsed < _delayMs)
            {
                await Task.Delay((int)(_delayMs - elapsed), cancellationToken);
            }
            _lastRequest = DateTime.UtcNow;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public void Dispose()
    {
        _semaphore.Dispose();
        GC.SuppressFinalize(this);
    }
}
