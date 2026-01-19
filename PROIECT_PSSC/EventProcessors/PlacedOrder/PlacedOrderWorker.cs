using events;
namespace eventProcessors;

public class PlacedOrderWorker : IHostedService
{
    public PlacedOrderWorker(IEventListener eventListener)
    {
        _eventListener = eventListener;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Worker started...");
        return _eventListener.StartAsync("orders", "placedOrderSubscriber", cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Worker stopped!");
        return _eventListener.StopAsync(cancellationToken);
    }

    private readonly IEventListener _eventListener;
}