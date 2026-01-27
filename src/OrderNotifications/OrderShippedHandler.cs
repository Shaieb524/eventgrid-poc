using Azure.Messaging.EventGrid;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderNotifications;

public class OrderShippedHandler
{
    private readonly ILogger<OrderShippedHandler> _logger;

    public OrderShippedHandler(ILogger<OrderShippedHandler> logger)
    {
        _logger = logger;
    }

    [Function(nameof(OrderShippedHandler))]
    public void Run([EventGridTrigger] EventGridEvent eventGridEvent)
    {
        _logger.LogInformation("=== ORDER SHIPPED ===");
        _logger.LogInformation("Event ID: {Id}", eventGridEvent.Id);
        _logger.LogInformation("Subject: {Subject}", eventGridEvent.Subject);
        _logger.LogInformation("Data: {Data}", eventGridEvent.Data);
        _logger.LogInformation("Simulating: Notifying customer of shipment...");
    }
}