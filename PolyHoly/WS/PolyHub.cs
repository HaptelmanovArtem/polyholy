using Microsoft.AspNetCore.SignalR;

namespace PolyHoly.WS;

public class PolyHub : Hub
{
    private readonly PolyListenerManager _manager;

    public PolyHub(PolyListenerManager manager)
    {
        _manager = manager;
    }
    
    public async Task Subscribe(string clobTokenId)
    {
        await _manager.StartNew(clobTokenId);
    }
}