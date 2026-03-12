using PolyHoly.DataLayer;
using PolyHoly.Polymarket;

namespace PolyHoly.Collector;

public class CollectorBackground : BackgroundService
{
    private readonly PeriodicTimer _periodicTimer;
    private readonly GammaClient _gammaClient;
    private readonly EventRepository _eventRepository;

    public CollectorBackground(GammaClient gammaClient, EventRepository eventRepository)
    {
        _gammaClient = gammaClient;
        _eventRepository = eventRepository;
        _periodicTimer = new PeriodicTimer(TimeSpan.FromMinutes(1));
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (await _periodicTimer.WaitForNextTickAsync(stoppingToken))
        {
            await foreach (var events in _gammaClient.GetAllActiveEvents().WithCancellation(stoppingToken))
            {
                await _eventRepository.UpsertManyAsync(events);
            }
        }
    }
}