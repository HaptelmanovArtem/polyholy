using System.Collections.Concurrent;

namespace PolyHoly.WS;

public class PolyListenerManager : IDisposable
{
    private readonly ILogger _logger;
    private readonly PolyMessageQueue _polyMessageQueue;
    private readonly ConcurrentDictionary<string, PolyListener> _listeners = new();

    public PolyListenerManager(ILoggerFactory logger, PolyMessageQueue polyMessageQueue)
    {
        _logger = logger.CreateLogger("PolyListener");
        _polyMessageQueue = polyMessageQueue;
    }
    
    public async Task StartNew(string assetId)
    {
        // buggy
        var listener = new PolyListener(_logger, assetId, _polyMessageQueue);
        if (_listeners.TryAdd(assetId, listener))
            return;
        
        await listener.StartAsync();
        
        _listeners.TryAdd(assetId, listener);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var listener in _listeners)
                listener.Value.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}