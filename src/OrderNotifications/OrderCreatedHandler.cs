using Azure.Messaging.EventGrid;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderNotifications;

public class OrderCreatedHandler
{
    private readonly ILogger<OrderCreatedHandler> _logger;

    public OrderCreatedHandler(ILogger<OrderCreatedHandler> logger)
    {
        _logger = logger;
    }

    [Function(nameof(OrderCreatedHandler))]
    public void Run([EventGridTrigger] EventGridEvent eventGridEvent)
    {
        _logger.LogInformation("=== ORDER CREATED ===");
        _logger.LogInformation("Event ID: {Id}", eventGridEvent.Id);
        _logger.LogInformation("Subject: {Subject}", eventGridEvent.Subject);
        _logger.LogInformation("Data: {Data}", eventGridEvent.Data);
        _logger.LogInformation("Simulating: Sending confirmation email to customer...");
    }
}