using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PolyHoly.WS;

public class PolyListener : IDisposable
{
    private readonly ILogger _logger;
    private readonly string _asset;
    private readonly PolyMessageQueue _polyMessageQueue;
    private readonly Func<string, Task> _callback;

    private ClientWebSocket? _webSocket;

    private event EventHandler<string> Connected;
    
    public WebSocketState State => _webSocket?.State ?? WebSocketState.Closed;
    
    public PolyListener(ILogger logger, string asset, PolyMessageQueue polyMessageQueue)
    {
        _logger = logger;
        _asset = asset;
        _polyMessageQueue = polyMessageQueue;
        Connected += OnConnected;
    }

    public async Task StartAsync()
    {
        try
        {
            await ConnectAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            throw;
        }
    }

    private async Task ConnectAsync()
    {
        _webSocket = new ClientWebSocket();
        _webSocket.Options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        _webSocket.Options.KeepAliveTimeout = TimeSpan.FromSeconds(30);

        await _webSocket.ConnectAsync(new Uri("wss://ws-subscriptions-clob.polymarket.com/ws/market"),
            CancellationToken.None);

        Connected.Invoke(this, _asset);

        _ = new TaskFactory()
            .StartNew(ReceiveLoop, TaskCreationOptions.LongRunning);
        
        await SendMessageAsync(new
        {
            type = "market",
            assets_ids = new[] { _asset },
            initial_dump = true
        });
    }

    private async Task SendMessageAsync(object message)
    {
        if (_webSocket!.State != WebSocketState.Open)
        {
            throw new InvalidOperationException("WebSocket is not connected");
        }

        var json = JsonSerializer.Serialize(message);
        var bytes = Encoding.UTF8.GetBytes(json);

        await _webSocket.SendAsync(
            buffer: new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            endOfMessage: true,
            CancellationToken.None
        );
    }

    private async Task ReceiveLoop()
    {
        var buffer = new ArraySegment<byte>(new byte[4096]);

        while (_webSocket is not null && State is WebSocketState.Open)
        {
            try
            {
                var result = await _webSocket.ReceiveAsync(
                    buffer,
                    CancellationToken.None
                );

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer.Array, 0, result.Count);
                    _polyMessageQueue.Publish(message);
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    _logger.LogCritical("Closing WebSocket");
                    break;
                }
            }
            catch (WebSocketException ex)
            {
                _logger.LogCritical(ex, ex.Message);
                break;
            }
        }
    }

    private static void OnConnected(object? sender, string wsId)
    {
        Console.WriteLine($"{wsId}: Connected");
    }

    public void Dispose()
    {
        Connected += OnConnected;
        _webSocket?.Dispose();
    }
}