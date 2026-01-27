using System;
using Azure;
using Azure.Messaging.EventGrid;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(sp =>
{
    var config = builder.Configuration.GetSection("EventGrid");
    var endpoint = new Uri(config["TopicEndpoint"]!);
    var key = new AzureKeyCredential(config["TopicKey"]!);
    return new EventGridPublisherClient(endpoint, key);
});

var app = builder.Build();

app.MapPost("/orders", async (CreateOrderRequest request, EventGridPublisherClient eventGridClient) =>
{
    var orderId = Guid.NewGuid();
    
    var @event = new EventGridEvent(
        subject: $"/orders/{orderId}",
        eventType: "OrderCreated", // this going to be a filter
        dataVersion: "1.0",
        data: new { OrderId = orderId, request.CustomerName, request.Amount }
    );

    await eventGridClient.SendEventAsync(@event);    

    return Results.Created($"/orders/{orderId}", new 
    { 
        Id = orderId, 
        request.CustomerName, 
        request.Amount 
    });
});

app.MapPost("/orders/{id}/ship", async (Guid id, EventGridPublisherClient eventGridClient) =>
{
    var @event = new EventGridEvent(
        subject: $"/orders/{id}",
        eventType: "OrderShipped", // this going to be a filter
        dataVersion: "1.0",
        data: new { OrderId = id, ShippedAt = DateTime.UtcNow }
    );

    await eventGridClient.SendEventAsync(@event);    

    return Results.Ok(new 
    { 
        Id = id, 
        Status = "Shipped" 
    });
});

app.Run();

public record CreateOrderRequest(string CustomerName, decimal Amount);