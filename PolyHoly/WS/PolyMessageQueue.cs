using System.Threading.Channels;
using Microsoft.AspNetCore.SignalR;

namespace PolyHoly.WS;

public class PolyMessageQueue
{
    private readonly Channel<string> _channel;

    public PolyMessageQueue()
    {
        _channel = Channel.CreateBounded<string>(new BoundedChannelOptions(1000)
        {
            SingleReader = true,
            SingleWriter = false,
        });
    }

    public void Publish(string message)
    {
        _channel.Writer.TryWrite(message);
    }

    public IEnumerable<string> Consume()
    {
        while (_channel.Reader.TryRead(out var message))
        {
            yield return message;
        }
    }
}

public class PolyMessagesBroadcast : BackgroundService
{
    private readonly PolyMessageQueue _polyMessageQueue;
    private readonly IHubContext<PolyHub> _context;
    private readonly PeriodicTimer _timer;


    public PolyMessagesBroadcast(PolyMessageQueue polyMessageQueue, IHubContext<PolyHub> context)
    {
        _polyMessageQueue = polyMessageQueue;
        _context = context;
        _timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (await _timer.WaitForNextTickAsync(stoppingToken))
        {
            foreach (var message in _polyMessageQueue.Consume())
            {
                await _context.Clients.All.SendAsync("poly", message, stoppingToken);
            }
        }
    }
}